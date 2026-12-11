package identity

import (
	"crypto/hmac"
	"crypto/sha256"
	"encoding/base64"
	"strings"
	"testing"
	"time"
)

func TestIssueAndVerify(t *testing.T) {
	now := time.Unix(1_800_000_000, 0)
	key := []byte("0123456789abcdef0123456789abcdef")
	token, err := Issue("customer-123", []string{"customer"}, key, now)
	if err != nil {
		t.Fatal(err)
	}
	claims, err := Verify(token, key, now)
	if err != nil {
		t.Fatal(err)
	}
	if claims.Subject != "customer-123" || len(claims.Roles) != 1 {
		t.Fatalf("unexpected claims: %+v", claims)
	}
}

func TestVerifyRejectsExpiredToken(t *testing.T) {
	now := time.Unix(1_800_000_000, 0)
	key := []byte("0123456789abcdef0123456789abcdef")
	token, err := Issue("customer-123", nil, key, now)
	if err != nil {
		t.Fatal(err)
	}
	if _, err := Verify(token, key, now.Add(16*time.Minute)); err == nil {
		t.Fatal("expected expired token to be rejected")
	}
}

func TestIssueRequiresStrongKey(t *testing.T) {
	if _, err := Issue("customer-123", nil, []byte("short"), time.Now()); err == nil {
		t.Fatal("expected short key to be rejected")
	}
}

func TestVerifyRejectsUnsupportedAlgorithmHeader(t *testing.T) {
	now := time.Unix(1_800_000_000, 0)
	key := []byte("0123456789abcdef0123456789abcdef")
	token, err := Issue("customer-123", nil, key, now)
	if err != nil {
		t.Fatal(err)
	}
	parts := strings.Split(token, ".")
	header := base64.RawURLEncoding.EncodeToString([]byte(`{"alg":"none","typ":"JWT"}`))
	body := header + "." + parts[1]
	mac := hmac.New(sha256.New, key)
	_, _ = mac.Write([]byte(body))
	forged := body + "." + base64.RawURLEncoding.EncodeToString(mac.Sum(nil))
	if _, err := Verify(forged, key, now); err == nil {
		t.Fatal("expected unsupported algorithm to be rejected")
	}
}
