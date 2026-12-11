package identity

import (
	"errors"
	"testing"
	"time"
)

func testKeyRing(t *testing.T) *KeyRing {
	t.Helper()
	ring, err := NewKeyRing([]KeyMaterial{
		{ID: "key-v1", Secret: []byte("0123456789abcdef0123456789abcdef"), Active: true},
	}, "key-v1")
	if err != nil {
		t.Fatal(err)
	}
	return ring
}

func TestKeyRotationVerifiesExistingTokensUntilRetirement(t *testing.T) {
	now := time.Date(2026, 3, 10, 12, 0, 0, 0, time.UTC)
	ring := testKeyRing(t)
	first, err := ring.Issue("customer-1", []string{"customer"}, now)
	if err != nil {
		t.Fatal(err)
	}
	if err := ring.Add(KeyMaterial{
		ID: "key-v2",
		Secret: []byte("abcdef0123456789abcdef0123456789"),
		Active: true,
	}); err != nil {
		t.Fatal(err)
	}
	if err := ring.Promote("key-v2"); err != nil {
		t.Fatal(err)
	}
	second, err := ring.Issue("customer-1", []string{"customer"}, now)
	if err != nil {
		t.Fatal(err)
	}
	for _, token := range []string{first, second} {
		claims, verifyErr := ring.Verify(token, now)
		if verifyErr != nil || claims.Subject != "customer-1" {
			t.Fatalf("token failed during key overlap: claims=%+v err=%v", claims, verifyErr)
		}
	}
	if err := ring.Retire("key-v1", now); err != nil {
		t.Fatal(err)
	}
	if _, err := ring.Verify(first, now); err != nil {
		t.Fatalf("retired key must remain available during grace period: %v", err)
	}
	if removed := ring.RemoveRetired(now.Add(time.Second)); removed != 1 {
		t.Fatalf("expected one retired key removed, got %d", removed)
	}
	if _, err := ring.Verify(first, now); !errors.Is(err, ErrUnknownSigningKey) {
		t.Fatalf("expected old key to be unavailable, got %v", err)
	}
}

func TestSessionRefreshRotatesCredentialAndDetectsReplay(t *testing.T) {
	now := time.Date(2026, 3, 10, 12, 0, 0, 0, time.UTC)
	manager, err := NewSessionManager(testKeyRing(t), 24*time.Hour)
	if err != nil {
		t.Fatal(err)
	}
	created, err := manager.Create("customer-2", []string{"customer"}, now)
	if err != nil {
		t.Fatal(err)
	}
	rotated, err := manager.Rotate(created.RefreshToken, now.Add(time.Minute))
	if err != nil {
		t.Fatal(err)
	}
	if rotated.RefreshToken == created.RefreshToken {
		t.Fatal("refresh credential was not rotated")
	}
	if !manager.IsActive(created.Session.ID, now.Add(2*time.Minute)) {
		t.Fatal("session should remain active after refresh")
	}
	if _, err := manager.Rotate(created.RefreshToken, now.Add(3*time.Minute)); !errors.Is(err, ErrRefreshReuseDetected) {
		t.Fatalf("expected replay detection, got %v", err)
	}
	if manager.IsActive(created.Session.ID, now.Add(4*time.Minute)) {
		t.Fatal("refresh replay should revoke the session")
	}
}

func TestSessionExpiryAndGlobalRevocation(t *testing.T) {
	now := time.Date(2026, 3, 10, 12, 0, 0, 0, time.UTC)
	manager, err := NewSessionManager(testKeyRing(t), time.Hour)
	if err != nil {
		t.Fatal(err)
	}
	first, err := manager.Create("customer-3", []string{"customer"}, now)
	if err != nil {
		t.Fatal(err)
	}
	second, err := manager.Create("customer-3", []string{"customer"}, now.Add(time.Second))
	if err != nil {
		t.Fatal(err)
	}
	if count := manager.RevokeAll("customer-3", now.Add(time.Minute)); count != 2 {
		t.Fatalf("expected two sessions revoked, got %d", count)
	}
	if manager.IsActive(first.Session.ID, now.Add(2*time.Minute)) ||
		manager.IsActive(second.Session.ID, now.Add(2*time.Minute)) {
		t.Fatal("revoked sessions must be inactive")
	}
	if removed := manager.Prune(now.Add(48 * time.Hour)); removed != 2 {
		t.Fatalf("expected two old sessions pruned, got %d", removed)
	}
}

func TestPolicyEngineAppliesLeastPrivilegeByRole(t *testing.T) {
	engine := DefaultBankingPolicy()
	now := time.Date(2026, 3, 10, 12, 0, 0, 0, time.UTC)
	customer := Claims{Subject: "customer-4", Roles: []string{"customer"}}
	allowed := engine.Authorize(customer, ResourcePayments, ActionCreate, now)
	if !allowed.Allowed || allowed.MatchedRole != "customer" {
		t.Fatalf("expected customer payment permission: %+v", allowed)
	}
	denied := engine.Authorize(customer, ResourceAuditEvents, ActionExport, now)
	if denied.Allowed || denied.Reason != "NO_MATCHING_PERMISSION" {
		t.Fatalf("customer must not export audit events: %+v", denied)
	}
	underwriter := Claims{Subject: "staff-1", Roles: []string{"underwriter"}}
	if !engine.Authorize(underwriter, ResourceLoans, ActionApprove, now).Allowed {
		t.Fatal("underwriter should approve loan decisions")
	}
	if engine.Authorize(underwriter, ResourcePayments, ActionCreate, now).Allowed {
		t.Fatal("underwriter must not create customer payments")
	}
}

func TestNormalizeRolesRejectsMalformedAndDeduplicates(t *testing.T) {
	roles, err := NormalizeRoles([]string{" Customer ", "customer", "underwriter"})
	if err != nil {
		t.Fatal(err)
	}
	if len(roles) != 2 || roles[0] != "customer" || roles[1] != "underwriter" {
		t.Fatalf("unexpected normalized roles: %v", roles)
	}
	for _, invalid := range [][]string{{""}, {"admin:all"}, {string(make([]byte, 41))}} {
		if _, err := NormalizeRoles(invalid); err == nil {
			t.Fatalf("expected malformed roles to fail: %q", invalid)
		}
	}
}

func TestAttemptLimiterBlocksThenResetsOnSuccess(t *testing.T) {
	now := time.Date(2026, 3, 10, 12, 0, 0, 0, time.UTC)
	limiter, err := NewAttemptLimiter(AttemptPolicy{
		MaxAttempts: 3,
		Window: 10 * time.Minute,
		Cooldown: 5 * time.Minute,
	})
	if err != nil {
		t.Fatal(err)
	}
	for attempt := 0; attempt < 3; attempt++ {
		if _, err := limiter.RecordFailure("customer-5", now.Add(time.Duration(attempt)*time.Second)); err != nil {
			t.Fatal(err)
		}
	}
	blockedAt := now.Add(3 * time.Second)
	if limiter.Allow("customer-5", blockedAt) {
		t.Fatal("subject should be blocked after reaching attempt limit")
	}
	if got := limiter.RetryAfter("customer-5", blockedAt); got != 5*time.Minute-3*time.Second {
		t.Fatalf("unexpected retry delay: %s", got)
	}
	limiter.RecordSuccess("customer-5")
	if !limiter.Allow("customer-5", blockedAt) {
		t.Fatal("successful authentication should reset failed attempts")
	}
}

func TestAuditLogRetainsNewestEventsAndSupportsCursor(t *testing.T) {
	log := NewAuditLog(2)
	now := time.Date(2026, 3, 10, 12, 0, 0, 0, time.UTC)
	for _, subject := range []string{"a", "b", "c"} {
		if err := log.Append(AuditEvent{
			Subject: subject,
			EventType: "TOKEN_VERIFIED",
			Reason: "VALID_SIGNATURE",
			OccurredAt: now,
		}); err != nil {
			t.Fatal(err)
		}
	}
	events := log.List("", 10)
	if len(events) != 2 || events[0].Subject != "c" || events[1].Subject != "b" {
		t.Fatalf("unexpected retained events: %+v", events)
	}
	if len(log.Since(2, "")) != 1 || log.Since(2, "")[0].Subject != "c" {
		t.Fatal("audit cursor did not return events after the requested ID")
	}
}

func TestTokenServiceAuditsIssueAndEnforcesSessionOnAuthorization(t *testing.T) {
	now := time.Date(2026, 3, 10, 12, 0, 0, 0, time.UTC)
	ring := testKeyRing(t)
	sessions, err := NewSessionManager(ring, 24*time.Hour)
	if err != nil {
		t.Fatal(err)
	}
	audit := NewAuditLog(20)
	service, err := NewTokenService(ring, sessions, DefaultBankingPolicy(), audit)
	if err != nil {
		t.Fatal(err)
	}
	pair, err := service.CreateSession("customer-6", []string{"customer"}, now)
	if err != nil {
		t.Fatal(err)
	}
	if _, err := service.Authorize(pair.AccessToken, ResourcePayments, ActionCreate, now); err != nil {
		t.Fatal(err)
	}
	if _, err := service.Authorize(pair.AccessToken, ResourceAuditEvents, ActionExport, now); !errors.Is(err, ErrAuthorizationDenied) {
		t.Fatalf("expected least-privilege denial, got %v", err)
	}
	if err := service.Revoke(pair.Session.ID, "customer-6", now.Add(time.Second)); err != nil {
		t.Fatal(err)
	}
	if _, err := service.Verify(pair.AccessToken, now.Add(2*time.Second)); !errors.Is(err, ErrSessionRevoked) {
		t.Fatalf("revoked session token should no longer verify, got %v", err)
	}
	if audit.Count() < 4 {
		t.Fatalf("expected lifecycle and authorization events in audit, got %d", audit.Count())
	}
}
