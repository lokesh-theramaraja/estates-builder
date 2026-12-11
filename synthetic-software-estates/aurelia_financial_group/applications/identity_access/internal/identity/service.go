package identity

import (
	"errors"
	"time"
)

var (
	ErrUnknownRole       = errors.New("role is not defined by the active authorization policy")
	ErrAuthorizationDenied = errors.New("access denied by authorization policy")
)

type TokenService struct {
	keyRing   *KeyRing
	sessions  *SessionManager
	policies  *PolicyEngine
	audit     *AuditLog
}

func NewTokenService(
	keyRing *KeyRing,
	sessions *SessionManager,
	policies *PolicyEngine,
	audit *AuditLog,
) (*TokenService, error) {
	if keyRing == nil || sessions == nil || policies == nil {
		return nil, errors.New("key ring, session manager, and policy engine are required")
	}
	if audit == nil {
		audit = NewAuditLog(1000)
	}
	return &TokenService{
		keyRing: keyRing,
		sessions: sessions,
		policies: policies,
		audit: audit,
	}, nil
}

func (service *TokenService) CreateSession(
	subject string,
	roles []string,
	now time.Time,
) (TokenPair, error) {
	normalized, err := NormalizeRoles(roles)
	if err != nil {
		return TokenPair{}, err
	}
	known := make(map[string]struct{})
	for _, role := range service.policies.Roles() {
		known[role] = struct{}{}
	}
	for _, role := range normalized {
		if _, exists := known[role]; !exists {
			service.audit.Append(AuditEvent{
				Subject: subject,
				EventType: "SESSION_ISSUE_DENIED",
				Reason: "UNKNOWN_ROLE",
				OccurredAt: now,
			})
			return TokenPair{}, ErrUnknownRole
		}
	}
	pair, err := service.sessions.Create(subject, normalized, now)
	if err != nil {
		service.audit.Append(AuditEvent{
			Subject: subject,
			EventType: "SESSION_ISSUE_FAILED",
			Reason: "SESSION_MANAGER_REJECTED",
			OccurredAt: now,
		})
		return TokenPair{}, err
	}
	service.audit.Append(AuditEvent{
		Subject: subject,
		SessionID: pair.Session.ID,
		EventType: "SESSION_CREATED",
		Reason: "TRUSTED_IDENTITY_ASSERTION",
		OccurredAt: now,
	})
	return pair, nil
}

func (service *TokenService) Rotate(refreshToken string, now time.Time) (TokenPair, error) {
	pair, err := service.sessions.Rotate(refreshToken, now)
	event := AuditEvent{
		EventType: "SESSION_REFRESH_FAILED",
		Reason: "INVALID_REFRESH_CREDENTIAL",
		OccurredAt: now,
	}
	if err == nil {
		event.Subject = pair.Session.Subject
		event.SessionID = pair.Session.ID
		event.EventType = "SESSION_REFRESHED"
		event.Reason = "ROTATED_REFRESH_CREDENTIAL"
	} else if errors.Is(err, ErrRefreshReuseDetected) {
		event.EventType = "SESSION_REUSE_DETECTED"
		event.Reason = "REPLAYED_REFRESH_CREDENTIAL"
	}
	service.audit.Append(event)
	return pair, err
}

func (service *TokenService) Revoke(sessionID, subject string, now time.Time) error {
	if sessionID == "" || subject == "" {
		return errors.New("session identifier and subject are required")
	}
	err := service.sessions.Revoke(sessionID, now)
	reason := "SESSION_REVOKED"
	if err != nil {
		reason = "SESSION_REVOKE_FAILED"
	}
	service.audit.Append(AuditEvent{
		Subject: subject,
		SessionID: sessionID,
		EventType: reason,
		Reason: "CUSTOMER_OR_ADMIN_REQUEST",
		OccurredAt: now,
	})
	return err
}

func (service *TokenService) Verify(token string, now time.Time) (Claims, error) {
	claims, err := service.keyRing.Verify(token, now)
	if err != nil {
		service.audit.Append(AuditEvent{
			EventType: "TOKEN_VERIFY_FAILED",
			Reason: "SIGNATURE_OR_CLAIMS_INVALID",
			OccurredAt: now,
		})
		return Claims{}, err
	}
	if claims.SessionID != "" && !service.sessions.IsActive(claims.SessionID, now) {
		service.audit.Append(AuditEvent{
			Subject: claims.Subject,
			SessionID: claims.SessionID,
			EventType: "TOKEN_VERIFY_FAILED",
			Reason: "SESSION_INACTIVE",
			OccurredAt: now,
		})
		return Claims{}, ErrSessionRevoked
	}
	return claims, nil
}

func (service *TokenService) Authorize(
	token string,
	resource Resource,
	action Action,
	now time.Time,
) (AccessDecision, error) {
	claims, err := service.Verify(token, now)
	if err != nil {
		return AccessDecision{}, err
	}
	decision := service.policies.Authorize(claims, resource, action, now)
	event := AuditEvent{
		Subject: claims.Subject,
		SessionID: claims.SessionID,
		EventType: "AUTHORIZATION_DECISION",
		Reason: decision.Reason,
		OccurredAt: now,
	}
	if decision.Allowed {
		event.Outcome = "ALLOW"
	} else {
		event.Outcome = "DENY"
	}
	service.audit.Append(event)
	if !decision.Allowed {
		return decision, ErrAuthorizationDenied
	}
	return decision, nil
}

func (service *TokenService) Sessions(subject string, now time.Time) []SessionView {
	return service.sessions.List(subject, now)
}

func (service *TokenService) AuditEvents(subject string, limit int) []AuditEvent {
	return service.audit.List(subject, limit)
}
