package com.aurelia.ledger;

import java.time.Instant;
import java.time.Duration;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.UUID;

public final class AccountHoldService {
    public enum HoldStatus {
        ACTIVE,
        RELEASED,
        CAPTURED,
        EXPIRED
    }

    public record Hold(
            UUID holdId,
            UUID accountId,
            String idempotencyKey,
            long amountMinor,
            String currency,
            String reason,
            HoldStatus status,
            Instant createdAt,
            Instant expiresAt,
            Instant closedAt) {}

    public record HoldRequest(
            UUID accountId,
            String idempotencyKey,
            long amountMinor,
            String currency,
            String reason,
            Instant expiresAt) {}

    private final Map<UUID, Hold> holds = new HashMap<>();
    private final Map<String, UUID> idempotencyIndex = new HashMap<>();

    public synchronized Hold place(
            HoldRequest request,
            long availableBalanceMinor,
            Instant now) {
        validateRequest(request, now);
        String scope = request.accountId() + ":" + request.idempotencyKey();
        UUID previousId = idempotencyIndex.get(scope);
        if (previousId != null) {
            Hold previous = holds.get(previousId);
            if (previous.amountMinor() == request.amountMinor()
                    && previous.currency().equals(request.currency())
                    && previous.reason().equals(request.reason())) {
                return previous;
            }
            throw new IllegalStateException("Hold idempotency key was reused with different details");
        }
        expireForAccount(request.accountId(), now);
        long activeTotal = activeHolds(request.accountId(), request.currency()).stream()
                .mapToLong(Hold::amountMinor)
                .reduce(0, Math::addExact);
        long remaining = Math.subtractExact(availableBalanceMinor, activeTotal);
        if (request.amountMinor() > remaining) {
            throw new IllegalStateException("Hold exceeds unreserved available balance");
        }
        Hold hold = new Hold(
                UUID.randomUUID(),
                request.accountId(),
                request.idempotencyKey(),
                request.amountMinor(),
                request.currency(),
                request.reason().strip(),
                HoldStatus.ACTIVE,
                now,
                request.expiresAt(),
                null);
        holds.put(hold.holdId(), hold);
        idempotencyIndex.put(scope, hold.holdId());
        return hold;
    }

    public synchronized Hold release(UUID holdId, Instant now) {
        return close(holdId, HoldStatus.RELEASED, now);
    }

    public synchronized Hold capture(UUID holdId, Instant now) {
        return close(holdId, HoldStatus.CAPTURED, now);
    }

    public synchronized Hold get(UUID holdId, Instant now) {
        expire(holdId, now);
        Hold hold = holds.get(holdId);
        if (hold == null) {
            throw new IllegalArgumentException("Account hold does not exist");
        }
        return hold;
    }

    public synchronized List<Hold> listActive(UUID accountId, Instant now) {
        Objects.requireNonNull(accountId, "Account identifier is required");
        expireForAccount(accountId, now);
        return holds.values().stream()
                .filter(hold -> hold.accountId().equals(accountId))
                .filter(hold -> hold.status() == HoldStatus.ACTIVE)
                .sorted(Comparator.comparing(Hold::createdAt))
                .toList();
    }

    public synchronized long totalActive(UUID accountId, String currency, Instant now) {
        return listActive(accountId, now).stream()
                .filter(hold -> hold.currency().equals(currency))
                .mapToLong(Hold::amountMinor)
                .reduce(0, Math::addExact);
    }

    public synchronized int expireDue(Instant now) {
        Objects.requireNonNull(now, "Current time is required");
        List<UUID> due = holds.values().stream()
                .filter(hold -> hold.status() == HoldStatus.ACTIVE)
                .filter(hold -> !hold.expiresAt().isAfter(now))
                .map(Hold::holdId)
                .toList();
        for (UUID holdId : due) {
            close(holdId, HoldStatus.EXPIRED, now);
        }
        return due.size();
    }

    public synchronized List<Hold> history(UUID accountId, int limit) {
        if (limit < 1 || limit > 500) {
            throw new IllegalArgumentException("History limit must be between 1 and 500");
        }
        List<Hold> history = new ArrayList<>();
        for (Hold hold : holds.values()) {
            if (hold.accountId().equals(accountId)) {
                history.add(hold);
            }
        }
        history.sort(Comparator.comparing(Hold::createdAt).reversed());
        return history.stream().limit(limit).toList();
    }

    private Hold close(UUID holdId, HoldStatus target, Instant now) {
        Objects.requireNonNull(now, "Current time is required");
        Hold hold = holds.get(holdId);
        if (hold == null) {
            throw new IllegalArgumentException("Account hold does not exist");
        }
        if (hold.status() == target) {
            return hold;
        }
        if (hold.status() != HoldStatus.ACTIVE) {
            throw new IllegalStateException("A closed hold cannot transition to " + target);
        }
        Hold closed = new Hold(
                hold.holdId(),
                hold.accountId(),
                hold.idempotencyKey(),
                hold.amountMinor(),
                hold.currency(),
                hold.reason(),
                target,
                hold.createdAt(),
                hold.expiresAt(),
                now);
        holds.put(holdId, closed);
        return closed;
    }

    private void expire(UUID holdId, Instant now) {
        Hold hold = holds.get(holdId);
        if (hold != null && hold.status() == HoldStatus.ACTIVE && !hold.expiresAt().isAfter(now)) {
            close(holdId, HoldStatus.EXPIRED, now);
        }
    }

    private void expireForAccount(UUID accountId, Instant now) {
        for (Hold hold : List.copyOf(holds.values())) {
            if (hold.accountId().equals(accountId)
                    && hold.status() == HoldStatus.ACTIVE
                    && !hold.expiresAt().isAfter(now)) {
                close(hold.holdId(), HoldStatus.EXPIRED, now);
            }
        }
    }

    private List<Hold> activeHolds(UUID accountId, String currency) {
        return holds.values().stream()
                .filter(hold -> hold.accountId().equals(accountId))
                .filter(hold -> hold.currency().equals(currency))
                .filter(hold -> hold.status() == HoldStatus.ACTIVE)
                .toList();
    }

    private static void validateRequest(HoldRequest request, Instant now) {
        Objects.requireNonNull(request, "Hold request is required");
        Objects.requireNonNull(now, "Current time is required");
        Objects.requireNonNull(request.accountId(), "Account identifier is required");
        if (request.idempotencyKey() == null
                || !request.idempotencyKey().matches("[A-Za-z0-9._:-]{8,80}")) {
            throw new IllegalArgumentException("Hold idempotency key is invalid");
        }
        if (request.amountMinor() <= 0) {
            throw new IllegalArgumentException("Hold amount must be positive");
        }
        if (request.currency() == null || !request.currency().matches("[A-Z]{3}")) {
            throw new IllegalArgumentException("Hold currency is invalid");
        }
        if (request.reason() == null || request.reason().isBlank() || request.reason().length() > 120) {
            throw new IllegalArgumentException("Hold reason must contain 1-120 characters");
        }
        Objects.requireNonNull(request.expiresAt(), "Hold expiration is required");
        if (!request.expiresAt().isAfter(now) || request.expiresAt().isAfter(now.plus(Duration.ofDays(30)))) {
            throw new IllegalArgumentException("Hold expiration must be within the next 30 days");
        }
    }
}
