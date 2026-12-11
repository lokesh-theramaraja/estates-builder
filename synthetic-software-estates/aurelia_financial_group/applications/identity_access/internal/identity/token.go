package identity

import (
	"crypto/hmac"
	"crypto/sha256"
	"encoding/base64"
	"encoding/json"
	"errors"
	"strings"
	"time"
)

type Claims struct {
	Subject   string   `json:"sub"`
	Roles     []string `json:"roles"`
	ExpiresAt int64    `json:"exp"`
	SessionID string   `json:"sid,omitempty"`
}

func Issue(subject string, roles []string, key []byte, now time.Time) (string, error) {
	return IssueWithKeyID(subject, roles, "default", key, now)
}

func IssueWithKeyID(subject string, roles []string, keyID string, key []byte, now time.Time) (string, error) {
	return IssueSessionToken(subject, roles, "", keyID, key, now)
}

func IssueSessionToken(subject string, roles []string, sessionID, keyID string, key []byte, now time.Time) (string, error) {
	if strings.TrimSpace(subject) == "" || len(key) < 32 {
		return "", errors.New("subject and 32-byte signing key are required")
	}
	if !validKeyID(keyID) {
		return "", errors.New("key identifier is invalid")
	}
	headerJSON, err := json.Marshal(struct {
		Algorithm string `json:"alg"`
		Type      string `json:"typ"`
		KeyID     string `json:"kid"`
	}{Algorithm: "HS256", Type: "JWT", KeyID: keyID})
	if err != nil {
		return "", err
	}
	header := base64.RawURLEncoding.EncodeToString(headerJSON)
	payload, err := json.Marshal(Claims{
		Subject: subject,
		Roles: append([]string(nil), roles...),
		ExpiresAt: now.Add(15 * time.Minute).Unix(),
		SessionID: sessionID,
	})
	if err != nil {
		return "", err
	}
	body := header + "." + base64.RawURLEncoding.EncodeToString(payload)
	mac := hmac.New(sha256.New, key)
	_, _ = mac.Write([]byte(body))
	return body + "." + base64.RawURLEncoding.EncodeToString(mac.Sum(nil)), nil
}

func Verify(token string, key []byte, now time.Time) (Claims, error) {
	var claims Claims
	parts := strings.Split(token, ".")
	if len(parts) != 3 || len(key) < 32 {
		return claims, errors.New("malformed token or invalid verification key")
	}
	headerJSON, err := base64.RawURLEncoding.DecodeString(parts[0])
	if err != nil {
		return claims, errors.New("malformed token header")
	}
	var header struct {
		Algorithm string `json:"alg"`
		Type      string `json:"typ"`
		KeyID     string `json:"kid"`
	}
	if err := json.Unmarshal(headerJSON, &header); err != nil || header.Algorithm != "HS256" || header.Type != "JWT" {
		return claims, errors.New("unsupported token header")
	}
	if header.KeyID != "" && !validKeyID(header.KeyID) {
		return claims, errors.New("invalid token key identifier")
	}
	body := parts[0] + "." + parts[1]
	provided, err := base64.RawURLEncoding.DecodeString(parts[2])
	if err != nil {
		return claims, errors.New("malformed token signature")
	}
	mac := hmac.New(sha256.New, key)
	_, _ = mac.Write([]byte(body))
	if !hmac.Equal(provided, mac.Sum(nil)) {
		return claims, errors.New("invalid token signature")
	}
	payload, err := base64.RawURLEncoding.DecodeString(parts[1])
	if err != nil {
		return claims, errors.New("malformed token claims")
	}
	if err := json.Unmarshal(payload, &claims); err != nil || claims.Subject == "" {
		return Claims{}, errors.New("invalid token claims")
	}
	if now.Unix() >= claims.ExpiresAt {
		return Claims{}, errors.New("token expired")
	}
	return claims, nil
}

func validKeyID(keyID string) bool {
	if len(keyID) < 1 || len(keyID) > 64 {
		return false
	}
	for _, character := range keyID {
		if !(character >= 'a' && character <= 'z') &&
			!(character >= 'A' && character <= 'Z') &&
			!(character >= '0' && character <= '9') &&
			character != '-' && character != '_' && character != '.' {
			return false
		}
	}
	return true
}
