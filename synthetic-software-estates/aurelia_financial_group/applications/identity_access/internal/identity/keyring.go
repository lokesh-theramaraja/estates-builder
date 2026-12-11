package identity

import (
	"encoding/base64"
	"encoding/json"
	"errors"
	"strings"
	"sync"
	"time"
)

var (
	ErrUnknownSigningKey = errors.New("token references an unknown signing key")
	ErrNoPrimaryKey      = errors.New("key ring has no active signing key")
)

type KeyMaterial struct {
	ID        string
	Secret    []byte
	Active    bool
	AddedAt   time.Time
	RetireAt  *time.Time
}

type KeyRing struct {
	mu       sync.RWMutex
	keys     map[string]KeyMaterial
	primary  string
}

func NewKeyRing(material []KeyMaterial, primaryID string) (*KeyRing, error) {
	if len(material) == 0 {
		return nil, errors.New("at least one signing key is required")
	}
	keys := make(map[string]KeyMaterial, len(material))
	for _, candidate := range material {
		if !validKeyID(candidate.ID) {
			return nil, errors.New("signing key identifier is invalid")
		}
		if len(candidate.Secret) < 32 {
			return nil, errors.New("signing keys must contain at least 32 bytes")
		}
		if _, exists := keys[candidate.ID]; exists {
			return nil, errors.New("duplicate signing key identifier")
		}
		candidate.Secret = append([]byte(nil), candidate.Secret...)
		keys[candidate.ID] = candidate
	}
	current, ok := keys[primaryID]
	if !ok || !current.Active {
		return nil, ErrNoPrimaryKey
	}
	return &KeyRing{keys: keys, primary: primaryID}, nil
}

func (ring *KeyRing) PrimaryID() string {
	ring.mu.RLock()
	defer ring.mu.RUnlock()
	return ring.primary
}

func (ring *KeyRing) KeyIDs() []string {
	ring.mu.RLock()
	defer ring.mu.RUnlock()
	result := make([]string, 0, len(ring.keys))
	for id := range ring.keys {
		result = append(result, id)
	}
	return result
}

func (ring *KeyRing) Add(candidate KeyMaterial) error {
	if !validKeyID(candidate.ID) || len(candidate.Secret) < 32 {
		return errors.New("new signing key requires a valid identifier and at least 32 bytes")
	}
	ring.mu.Lock()
	defer ring.mu.Unlock()
	if _, exists := ring.keys[candidate.ID]; exists {
		return errors.New("signing key identifier already exists")
	}
	candidate.Secret = append([]byte(nil), candidate.Secret...)
	ring.keys[candidate.ID] = candidate
	return nil
}

func (ring *KeyRing) Promote(keyID string) error {
	ring.mu.Lock()
	defer ring.mu.Unlock()
	candidate, ok := ring.keys[keyID]
	if !ok {
		return ErrUnknownSigningKey
	}
	if !candidate.Active {
		return errors.New("retired key cannot be promoted")
	}
	ring.primary = keyID
	return nil
}

func (ring *KeyRing) Retire(keyID string, at time.Time) error {
	ring.mu.Lock()
	defer ring.mu.Unlock()
	if keyID == ring.primary {
		return errors.New("primary signing key cannot be retired")
	}
	candidate, ok := ring.keys[keyID]
	if !ok {
		return ErrUnknownSigningKey
	}
	candidate.Active = false
	candidate.RetireAt = &at
	ring.keys[keyID] = candidate
	return nil
}

func (ring *KeyRing) Issue(subject string, roles []string, now time.Time) (string, error) {
	return ring.IssueForSession(subject, roles, "", now)
}

func (ring *KeyRing) IssueForSession(subject string, roles []string, sessionID string, now time.Time) (string, error) {
	ring.mu.RLock()
	keyID := ring.primary
	candidate, ok := ring.keys[keyID]
	ring.mu.RUnlock()
	if !ok || !candidate.Active {
		return "", ErrNoPrimaryKey
	}
	return IssueSessionToken(subject, roles, sessionID, keyID, candidate.Secret, now)
}

func (ring *KeyRing) Verify(token string, now time.Time) (Claims, error) {
	parts := strings.Split(token, ".")
	if len(parts) != 3 {
		return Claims{}, errors.New("malformed token")
	}
	headerJSON, err := base64.RawURLEncoding.DecodeString(parts[0])
	if err != nil {
		return Claims{}, errors.New("malformed token header")
	}
	var header struct {
		Algorithm string `json:"alg"`
		Type      string `json:"typ"`
		KeyID     string `json:"kid"`
	}
	if err := json.Unmarshal(headerJSON, &header); err != nil ||
		header.Algorithm != "HS256" || header.Type != "JWT" {
		return Claims{}, errors.New("unsupported token header")
	}
	keyID := header.KeyID
	if keyID == "" {
		keyID = "default"
	}
	ring.mu.RLock()
	candidate, ok := ring.keys[keyID]
	ring.mu.RUnlock()
	if !ok {
		return Claims{}, ErrUnknownSigningKey
	}
	return Verify(token, candidate.Secret, now)
}

func (ring *KeyRing) RemoveRetired(before time.Time) int {
	ring.mu.Lock()
	defer ring.mu.Unlock()
	removed := 0
	for keyID, candidate := range ring.keys {
		if candidate.Active || candidate.RetireAt == nil || !candidate.RetireAt.Before(before) {
			continue
		}
		delete(ring.keys, keyID)
		removed++
	}
	return removed
}

func cloneKeyMaterial(candidate KeyMaterial) KeyMaterial {
	candidate.Secret = append([]byte(nil), candidate.Secret...)
	if candidate.RetireAt != nil {
		retiredAt := *candidate.RetireAt
		candidate.RetireAt = &retiredAt
	}
	return candidate
}

func (ring *KeyRing) Describe() []KeyMaterial {
	ring.mu.RLock()
	defer ring.mu.RUnlock()
	result := make([]KeyMaterial, 0, len(ring.keys))
	for _, candidate := range ring.keys {
		result = append(result, cloneKeyMaterial(candidate))
	}
	return result
}
