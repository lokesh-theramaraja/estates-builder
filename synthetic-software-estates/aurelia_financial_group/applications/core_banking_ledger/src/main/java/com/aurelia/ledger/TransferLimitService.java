package com.aurelia.ledger;

import java.time.Instant;
import java.time.LocalDate;
import java.time.ZoneOffset;
import java.util.HashMap;
import java.util.Map;
import java.util.Objects;
import java.util.UUID;

public final class TransferLimitService {
    public enum TransferChannel {
        ONLINE,
        MOBILE,
        BRANCH,
        INTERNAL
    }

    public record LimitPolicy(
            long perTransferMinor,
            long dailyMinor,
            int dailyTransferCount,
            long newPayeePerTransferMinor,
            boolean newPayeeRequiresReview) {
        public LimitPolicy {
            if (perTransferMinor <= 0 || dailyMinor < perTransferMinor) {
                throw new IllegalArgumentException("Daily limit must be at least the per-transfer limit");
            }
            if (dailyTransferCount < 1 || dailyTransferCount > 500) {
                throw new IllegalArgumentException("Daily transfer count limit is out of range");
            }
            if (newPayeePerTransferMinor <= 0 || newPayeePerTransferMinor > perTransferMinor) {
                throw new IllegalArgumentException("New payee limit must be positive and no greater than the standard limit");
            }
        }
    }

    public record TransferAttempt(
            UUID customerId,
            String idempotencyKey,
            long amountMinor,
            String currency,
            TransferChannel channel,
            boolean newPayee,
            Instant occurredAt) {}

    public record LimitDecision(
            boolean allowed,
            boolean requiresReview,
            String reasonCode,
            long remainingDailyMinor,
            int remainingDailyCount) {}

    private record UsageKey(UUID customerId, LocalDate businessDate, String currency) {}
    private record Usage(long amountMinor, int transferCount) {}
    private record AcceptedTransfer(TransferAttempt attempt, LimitDecision decision) {}

    private final LimitPolicy policy;
    private final Map<UsageKey, Usage> usage = new HashMap<>();
    private final Map<String, AcceptedTransfer> idempotency = new HashMap<>();

    public TransferLimitService(LimitPolicy policy) {
        this.policy = Objects.requireNonNull(policy, "Limit policy is required");
    }

    public synchronized LimitDecision evaluate(TransferAttempt attempt) {
        validate(attempt);
        String scope = idempotencyScope(attempt.customerId(), attempt.idempotencyKey());
        AcceptedTransfer previous = idempotency.get(scope);
        if (previous != null) {
            if (sameRequest(previous.attempt(), attempt)) {
                return previous.decision();
            }
            throw new IllegalStateException("Transfer idempotency key was reused with different details");
        }
        UsageKey key = usageKey(attempt);
        Usage current = usage.getOrDefault(key, new Usage(0, 0));
        long remainingAmount = Math.max(0, policy.dailyMinor() - current.amountMinor());
        int remainingCount = Math.max(0, policy.dailyTransferCount() - current.transferCount());
        if (attempt.amountMinor() > policy.perTransferMinor()) {
            return deny("PER_TRANSFER_LIMIT", remainingAmount, remainingCount);
        }
        if (attempt.newPayee() && attempt.amountMinor() > policy.newPayeePerTransferMinor()) {
            return deny("NEW_PAYEE_LIMIT", remainingAmount, remainingCount);
        }
        if (attempt.amountMinor() > remainingAmount) {
            return deny("DAILY_AMOUNT_LIMIT", remainingAmount, remainingCount);
        }
        if (remainingCount == 0) {
            return deny("DAILY_COUNT_LIMIT", remainingAmount, remainingCount);
        }
        boolean review = attempt.newPayee() && policy.newPayeeRequiresReview();
        LimitDecision decision = new LimitDecision(
                true,
                review,
                review ? "NEW_PAYEE_REVIEW" : "WITHIN_LIMITS",
                remainingAmount - attempt.amountMinor(),
                remainingCount - 1);
        usage.put(key, new Usage(
                Math.addExact(current.amountMinor(), attempt.amountMinor()),
                Math.addExact(current.transferCount(), 1)));
        idempotency.put(scope, new AcceptedTransfer(attempt, decision));
        return decision;
    }

    public synchronized LimitDecision reverse(UUID customerId, String idempotencyKey) {
        Objects.requireNonNull(customerId, "Customer identifier is required");
        String scope = idempotencyScope(customerId, idempotencyKey);
        AcceptedTransfer accepted = idempotency.get(scope);
        if (accepted == null) {
            throw new IllegalArgumentException("Accepted transfer does not exist");
        }
        if (!accepted.decision().allowed()) {
            throw new IllegalStateException("A denied transfer cannot be reversed");
        }
        TransferAttempt attempt = accepted.attempt();
        UsageKey key = usageKey(attempt);
        Usage current = usage.get(key);
        if (current == null || current.transferCount() == 0
                || current.amountMinor() < attempt.amountMinor()) {
            throw new IllegalStateException("Daily usage ledger is inconsistent");
        }
        Usage reversed = new Usage(
                current.amountMinor() - attempt.amountMinor(),
                current.transferCount() - 1);
        usage.put(key, reversed);
        idempotency.remove(scope);
        return new LimitDecision(
                true,
                false,
                "LIMIT_RESERVATION_REVERSED",
                Math.max(0, policy.dailyMinor() - reversed.amountMinor()),
                Math.max(0, policy.dailyTransferCount() - reversed.transferCount()));
    }

    public synchronized LimitDecision remaining(UUID customerId, String currency, LocalDate date) {
        Objects.requireNonNull(customerId, "Customer identifier is required");
        if (currency == null || !currency.matches("[A-Z]{3}")) {
            throw new IllegalArgumentException("Currency must be an uppercase three-letter code");
        }
        Objects.requireNonNull(date, "Business date is required");
        Usage current = usage.getOrDefault(new UsageKey(customerId, date, currency), new Usage(0, 0));
        return new LimitDecision(
                true,
                false,
                "REMAINING",
                Math.max(0, policy.dailyMinor() - current.amountMinor()),
                Math.max(0, policy.dailyTransferCount() - current.transferCount()));
    }

    public synchronized int pruneBefore(LocalDate firstRetainedDate) {
        Objects.requireNonNull(firstRetainedDate, "First retained date is required");
        int before = usage.size();
        usage.keySet().removeIf(key -> key.businessDate().isBefore(firstRetainedDate));
        return before - usage.size();
    }

    private static LimitDecision deny(String reason, long remainingAmount, int remainingCount) {
        return new LimitDecision(false, false, reason, remainingAmount, remainingCount);
    }

    private static UsageKey usageKey(TransferAttempt attempt) {
        LocalDate day = attempt.occurredAt().atZone(ZoneOffset.UTC).toLocalDate();
        return new UsageKey(attempt.customerId(), day, attempt.currency());
    }

    private static String idempotencyScope(UUID customerId, String idempotencyKey) {
        if (idempotencyKey == null || idempotencyKey.isBlank()) {
            throw new IllegalArgumentException("Idempotency key is required");
        }
        return customerId + ":" + idempotencyKey;
    }

    private static boolean sameRequest(TransferAttempt left, TransferAttempt right) {
        return left.customerId().equals(right.customerId())
                && left.amountMinor() == right.amountMinor()
                && left.currency().equals(right.currency())
                && left.channel() == right.channel()
                && left.newPayee() == right.newPayee();
    }

    private static void validate(TransferAttempt attempt) {
        Objects.requireNonNull(attempt, "Transfer attempt is required");
        Objects.requireNonNull(attempt.customerId(), "Customer identifier is required");
        Objects.requireNonNull(attempt.channel(), "Transfer channel is required");
        Objects.requireNonNull(attempt.occurredAt(), "Transfer timestamp is required");
        if (attempt.idempotencyKey() == null
                || !attempt.idempotencyKey().matches("[A-Za-z0-9._:-]{8,80}")) {
            throw new IllegalArgumentException("Transfer idempotency key is invalid");
        }
        if (attempt.amountMinor() <= 0) {
            throw new IllegalArgumentException("Transfer amount must be positive");
        }
        if (attempt.currency() == null || !attempt.currency().matches("[A-Z]{3}")) {
            throw new IllegalArgumentException("Transfer currency is invalid");
        }
    }
}
