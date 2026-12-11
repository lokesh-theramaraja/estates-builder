package com.aurelia.ledger;

import java.time.Instant;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.UUID;

public final class LedgerReconciliationService {
    public enum Severity {
        INFO,
        WARNING,
        CRITICAL
    }

    public record PostingLine(
            UUID transactionId,
            UUID accountId,
            String currency,
            long signedAmountMinor,
            Instant postedAt) {
        public PostingLine {
            Objects.requireNonNull(transactionId, "Transaction identifier is required");
            Objects.requireNonNull(accountId, "Account identifier is required");
            Objects.requireNonNull(postedAt, "Posting time is required");
            if (currency == null || !currency.matches("[A-Z]{3}")) {
                throw new IllegalArgumentException("Currency must be an uppercase three-letter code");
            }
            if (signedAmountMinor == 0) {
                throw new IllegalArgumentException("Posting amount cannot be zero");
            }
        }
    }

    public record ReconciliationIssue(
            Severity severity,
            String code,
            String message,
            UUID transactionId,
            String currency,
            long differenceMinor) {}

    public record TransactionCheck(
            UUID transactionId,
            String currency,
            long debitTotalMinor,
            long creditTotalMinor,
            int entryCount,
            boolean balanced,
            Instant earliestPosting,
            Instant latestPosting) {}

    public record CurrencyTotals(
                String currency,
                long creditTotalMinor,
                long debitTotalMinor) {}

    public record ReconciliationReport(
            Instant generatedAt,
            int transactionsChecked,
            int balancedTransactions,
            int unbalancedTransactions,
            List<CurrencyTotals> currencyTotals,
            List<TransactionCheck> checks,
            List<ReconciliationIssue> issues) {
        public ReconciliationReport {
                currencyTotals = List.copyOf(currencyTotals);
            checks = List.copyOf(checks);
            issues = List.copyOf(issues);
        }
    }

    public ReconciliationReport reconcile(List<PostingLine> input, Instant generatedAt) {
        Objects.requireNonNull(input, "Posting lines are required");
        Objects.requireNonNull(generatedAt, "Report time is required");
        Map<UUID, List<PostingLine>> byTransaction = new HashMap<>();
        List<ReconciliationIssue> issues = new ArrayList<>();
        for (PostingLine line : input) {
            if (line == null) {
                issues.add(new ReconciliationIssue(
                        Severity.CRITICAL,
                        "NULL_POSTING",
                        "Input contained an empty posting line",
                        null,
                        null,
                        0));
                continue;
            }
            if (line.postedAt().isAfter(generatedAt)) {
                issues.add(new ReconciliationIssue(
                        Severity.WARNING,
                        "FUTURE_POSTING",
                        "Posting timestamp is later than the report time",
                        line.transactionId(),
                        line.currency(),
                        line.signedAmountMinor()));
            }
            byTransaction.computeIfAbsent(line.transactionId(), ignored -> new ArrayList<>()).add(line);
        }
        List<TransactionCheck> checks = new ArrayList<>();
        Map<String, long[]> totalsByCurrency = new HashMap<>();
        int unbalanced = 0;
        for (Map.Entry<UUID, List<PostingLine>> transaction : byTransaction.entrySet()) {
            TransactionCheck check = checkTransaction(transaction.getKey(), transaction.getValue());
            checks.add(check);
            long[] totals = totalsByCurrency.computeIfAbsent(check.currency(), ignored -> new long[2]);
            totals[0] = Math.addExact(totals[0], check.creditTotalMinor());
            totals[1] = Math.addExact(totals[1], check.debitTotalMinor());
            if (!check.balanced()) {
                unbalanced++;
                issues.add(new ReconciliationIssue(
                        Severity.CRITICAL,
                        "TRANSACTION_UNBALANCED",
                        check.entryCount() < 2
                                ? "Transaction must contain at least two posting lines"
                                : "Debit and credit totals do not balance",
                        check.transactionId(),
                        check.currency(),
                        check.creditTotalMinor() - check.debitTotalMinor()));
            }
        }
        checks.sort(Comparator.comparing(TransactionCheck::transactionId));
        issues.sort(Comparator
                .comparing(ReconciliationIssue::severity)
                .thenComparing(issue -> issue.transactionId() == null ? "" : issue.transactionId().toString()));
        List<CurrencyTotals> currencyTotals = totalsByCurrency.entrySet().stream()
                .map(entry -> new CurrencyTotals(entry.getKey(), entry.getValue()[0], entry.getValue()[1]))
                .sorted(Comparator.comparing(CurrencyTotals::currency))
                .toList();
        return new ReconciliationReport(
                generatedAt,
                checks.size(),
                checks.size() - unbalanced,
                unbalanced,
                currencyTotals,
                checks,
                issues);
    }

    public TransactionCheck checkTransaction(UUID transactionId, List<PostingLine> lines) {
        Objects.requireNonNull(transactionId, "Transaction identifier is required");
        Objects.requireNonNull(lines, "Posting lines are required");
        if (lines.isEmpty()) {
            return new TransactionCheck(transactionId, "", 0, 0, 0, false, null, null);
        }
        String currency = lines.get(0).currency();
        long debits = 0;
        long credits = 0;
        Instant earliest = null;
        Instant latest = null;
        for (PostingLine line : lines) {
            if (!transactionId.equals(line.transactionId())) {
                throw new IllegalArgumentException("Posting line belongs to a different transaction");
            }
            if (!currency.equals(line.currency())) {
                throw new IllegalArgumentException("A transaction cannot mix currencies");
            }
            if (line.signedAmountMinor() < 0) {
                debits = Math.addExact(debits, Math.negateExact(line.signedAmountMinor()));
            } else {
                credits = Math.addExact(credits, line.signedAmountMinor());
            }
            if (earliest == null || line.postedAt().isBefore(earliest)) {
                earliest = line.postedAt();
            }
            if (latest == null || line.postedAt().isAfter(latest)) {
                latest = line.postedAt();
            }
        }
        boolean balanced = lines.size() >= 2 && debits == credits;
        return new TransactionCheck(
                transactionId,
                currency,
                debits,
                credits,
                lines.size(),
                balanced,
                earliest,
                latest);
    }

    public List<PostingLine> forBusinessDate(
            List<PostingLine> lines,
            java.time.LocalDate businessDate,
            java.time.ZoneId businessZone) {
        Objects.requireNonNull(lines, "Posting lines are required");
        Objects.requireNonNull(businessDate, "Business date is required");
        Objects.requireNonNull(businessZone, "Business zone is required");
        return lines.stream()
                .filter(line -> line.postedAt().atZone(businessZone).toLocalDate().equals(businessDate))
                .sorted(Comparator.comparing(PostingLine::postedAt)
                        .thenComparing(PostingLine::transactionId))
                .toList();
    }
}
