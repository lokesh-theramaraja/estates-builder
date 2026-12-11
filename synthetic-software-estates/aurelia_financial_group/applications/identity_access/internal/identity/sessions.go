package identity

import (
	"crypto/rand"
	"crypto/sha256"
	"encoding/base64"
	"errors"
	"sort"
	"sync"
	"time"
)

var (
	ErrSessionNotFound       = errors.New("session does not exist")
	ErrSessionRevoked        = errors.New("session has been revoked")
	ErrSessionExpired        = errors.New("session has expired")
	ErrRefreshExpired        = errors.New("refresh credential has expired")
	ErrRefreshReuseDetected  = errors.New("refresh credential reuse detected")
	ErrInvalidSessionSubject = errors.New("session subject and roles are required")
)

const (
	defaultRefreshLifetime = 30 * 24 * time.Hour
	maxActiveSessions      = 8
)

type SessionStatus string

const (
	SessionActive  SessionStatus = "ACTIVE"
	SessionRevoked SessionStatus = "REVOKED"
	SessionExpired SessionStatus = "EXPIRED"
)

type SessionView struct {
	ID               string        `json:"sessionId"`
	Subject          string        `json:"subject"`
	Roles            []string      `json:"roles"`
	CreatedAt        time.Time     `json:"createdAt"`
	LastUsedAt       time.Time     `json:"lastUsedAt"`
	AccessExpiresAt  time.Time     `json:"accessExpiresAt"`
	RefreshExpiresAt time.Time     `json:"refreshExpiresAt"`
	RevokedAt        *time.Time    `json:"revokedAt,omitempty"`
	Status           SessionStatus `json:"status"`
}

type TokenPair struct {
	AccessToken      string    `json:"accessToken"`
	RefreshToken     string    `json:"refreshToken"`
	AccessExpiresAt  time.Time `json:"accessExpiresAt"`
	RefreshExpiresAt time.Time `json:"refreshExpiresAt"`
	Session          SessionView `json:"session"`
}

type storedSession struct {
	view        SessionView
	refreshHash [32]byte
}

type SessionManager struct {
	mu           sync.Mutex
	sessions     map[string]*storedSession
	refreshIndex map[[32]byte]string
	usedRefresh  map[[32]byte]string
	keyRing      *KeyRing
	refreshTTL   time.Duration
}

func NewSessionManager(keyRing *KeyRing, refreshLifetime time.Duration) (*SessionManager, error) {
	if keyRing == nil {
		return nil, errors.New("a signing key ring is required")
	}
	if refreshLifetime <= 0 {
		refreshLifetime = defaultRefreshLifetime
	}
	if refreshLifetime > 90*24*time.Hour {
		return nil, errors.New("refresh lifetime cannot exceed 90 days")
	}
	return &SessionManager{
		sessions:     make(map[string]*storedSession),
		refreshIndex: make(map[[32]byte]string),
		usedRefresh:  make(map[[32]byte]string),
		keyRing:      keyRing,
		refreshTTL:   refreshLifetime,
	}, nil
}

func (manager *SessionManager) Create(subject string, roles []string, now time.Time) (TokenPair, error) {
	if subject == "" || len(roles) == 0 {
		return TokenPair{}, ErrInvalidSessionSubject
	}
	sessionID, err := randomOpaqueToken(24)
	if err != nil {
		return TokenPair{}, err
	}
	refreshToken, err := randomOpaqueToken(32)
	if err != nil {
		return TokenPair{}, err
	}
	accessToken, err := manager.keyRing.IssueForSession(subject, roles, sessionID, now)
	if err != nil {
		return TokenPair{}, err
	}
	accessExpiry := now.Add(15 * time.Minute)
	refreshExpiry := now.Add(manager.refreshTTL)
	refreshHash := sha256.Sum256([]byte(refreshToken))
	view := SessionView{
		ID: sessionID,
		Subject: subject,
		Roles: append([]string(nil), roles...),
		CreatedAt: now,
		LastUsedAt: now,
		AccessExpiresAt: accessExpiry,
		RefreshExpiresAt: refreshExpiry,
		Status: SessionActive,
	}
	manager.mu.Lock()
	defer manager.mu.Unlock()
	manager.expireSubjectSessionsLocked(subject, now)
	if manager.activeCountLocked(subject) >= maxActiveSessions {
		return TokenPair{}, errors.New("active session limit reached")
	}
	manager.sessions[sessionID] = &storedSession{view: view, refreshHash: refreshHash}
	manager.refreshIndex[refreshHash] = sessionID
	return TokenPair{
		AccessToken: accessToken,
		RefreshToken: refreshToken,
		AccessExpiresAt: accessExpiry,
		RefreshExpiresAt: refreshExpiry,
		Session: cloneSessionView(view),
	}, nil
}

func (manager *SessionManager) Rotate(refreshToken string, now time.Time) (TokenPair, error) {
	if refreshToken == "" {
		return TokenPair{}, ErrSessionNotFound
	}
	oldHash := sha256.Sum256([]byte(refreshToken))
	manager.mu.Lock()
	defer manager.mu.Unlock()
	sessionID, ok := manager.refreshIndex[oldHash]
	if !ok {
		if sessionID, reused := manager.usedRefresh[oldHash]; reused {
			manager.revokeLocked(sessionID, now)
			return TokenPair{}, ErrRefreshReuseDetected
		}
		return TokenPair{}, ErrSessionNotFound
	}
	session := manager.sessions[sessionID]
	if session == nil {
		delete(manager.refreshIndex, oldHash)
		return TokenPair{}, ErrSessionNotFound
	}
	if session.view.Status != SessionActive {
		return TokenPair{}, ErrSessionRevoked
	}
	if !now.Before(session.view.RefreshExpiresAt) {
		manager.revokeLocked(sessionID, now)
		return TokenPair{}, ErrRefreshExpired
	}
	newRefresh, err := randomOpaqueToken(32)
	if err != nil {
		return TokenPair{}, err
	}
	access, err := manager.keyRing.IssueForSession(
		session.view.Subject,
		session.view.Roles,
		sessionID,
		now,
	)
	if err != nil {
		return TokenPair{}, err
	}
	newHash := sha256.Sum256([]byte(newRefresh))
	delete(manager.refreshIndex, oldHash)
	manager.usedRefresh[oldHash] = sessionID
	manager.refreshIndex[newHash] = sessionID
	session.refreshHash = newHash
	session.view.LastUsedAt = now
	session.view.AccessExpiresAt = now.Add(15 * time.Minute)
	return TokenPair{
		AccessToken: access,
		RefreshToken: newRefresh,
		AccessExpiresAt: session.view.AccessExpiresAt,
		RefreshExpiresAt: session.view.RefreshExpiresAt,
		Session: cloneSessionView(session.view),
	}, nil
}

func (manager *SessionManager) Revoke(sessionID string, now time.Time) error {
	manager.mu.Lock()
	defer manager.mu.Unlock()
	if _, ok := manager.sessions[sessionID]; !ok {
		return ErrSessionNotFound
	}
	manager.revokeLocked(sessionID, now)
	return nil
}

func (manager *SessionManager) RevokeAll(subject string, now time.Time) int {
	manager.mu.Lock()
	defer manager.mu.Unlock()
	revoked := 0
	for sessionID, session := range manager.sessions {
		if session.view.Subject == subject && session.view.Status == SessionActive {
			manager.revokeLocked(sessionID, now)
			revoked++
		}
	}
	return revoked
}

func (manager *SessionManager) IsActive(sessionID string, now time.Time) bool {
	manager.mu.Lock()
	defer manager.mu.Unlock()
	session, ok := manager.sessions[sessionID]
	if !ok || session.view.Status != SessionActive {
		return false
	}
	if !now.Before(session.view.RefreshExpiresAt) {
		manager.revokeLocked(sessionID, now)
		return false
	}
	session.view.LastUsedAt = now
	return true
}

func (manager *SessionManager) List(subject string, now time.Time) []SessionView {
	manager.mu.Lock()
	defer manager.mu.Unlock()
	manager.expireSubjectSessionsLocked(subject, now)
	result := make([]SessionView, 0)
	for _, session := range manager.sessions {
		if session.view.Subject == subject {
			result = append(result, cloneSessionView(session.view))
		}
	}
	sort.Slice(result, func(i, j int) bool {
		return result[i].CreatedAt.After(result[j].CreatedAt)
	})
	return result
}

func (manager *SessionManager) Prune(before time.Time) int {
	manager.mu.Lock()
	defer manager.mu.Unlock()
	removed := 0
	for sessionID, session := range manager.sessions {
		if session.view.Status == SessionActive || session.view.LastUsedAt.After(before) {
			continue
		}
		delete(manager.refreshIndex, session.refreshHash)
		delete(manager.sessions, sessionID)
		removed++
	}
	for refreshHash, sessionID := range manager.usedRefresh {
		if _, exists := manager.sessions[sessionID]; !exists {
			delete(manager.usedRefresh, refreshHash)
		}
	}
	return removed
}

func (manager *SessionManager) activeCountLocked(subject string) int {
	count := 0
	for _, session := range manager.sessions {
		if session.view.Subject == subject && session.view.Status == SessionActive {
			count++
		}
	}
	return count
}

func (manager *SessionManager) expireSubjectSessionsLocked(subject string, now time.Time) {
	for sessionID, session := range manager.sessions {
		if session.view.Subject == subject && session.view.Status == SessionActive &&
			!now.Before(session.view.RefreshExpiresAt) {
			manager.revokeLocked(sessionID, now)
			session.view.Status = SessionExpired
		}
	}
}

func (manager *SessionManager) revokeLocked(sessionID string, now time.Time) {
	session, ok := manager.sessions[sessionID]
	if !ok || session.view.Status == SessionRevoked {
		return
	}
	session.view.Status = SessionRevoked
	session.view.RevokedAt = &now
	delete(manager.refreshIndex, session.refreshHash)
}

func cloneSessionView(view SessionView) SessionView {
	view.Roles = append([]string(nil), view.Roles...)
	if view.RevokedAt != nil {
		revokedAt := *view.RevokedAt
		view.RevokedAt = &revokedAt
	}
	return view
}

func randomOpaqueToken(size int) (string, error) {
	buffer := make([]byte, size)
	if _, err := rand.Read(buffer); err != nil {
		return "", err
	}
	return base64.RawURLEncoding.EncodeToString(buffer), nil
}
