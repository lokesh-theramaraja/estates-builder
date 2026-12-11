package com.aurelia.ledger;

import java.nio.charset.StandardCharsets;
import java.time.Instant;
import java.time.LocalDate;
import java.time.ZoneOffset;
import java.util.ArrayList;
import java.util.Base64;
import java.util.Comparator;
import java.util.List;
import java.util.Objects;
import java.util.UUID;

public final class StatementService {
    public enum Direction {
        CREDIT,
        DEBIT
    }

    public record StatementLine(
            UUID entryId,
            UUID transactionId,
            UUID accountId,
            Instant occurredAt,
            long signedAmountMinor,
            String currency,
            String narrative,
            String reference) {
        public StatementLine {
            Objects.requireNonNull(entryId, "Entry identifier is required");
            Objects.requireNonNull(transactionId, "Transaction identifier is required");
            Objects.requireNonNull(accountId, "Account identifier is required");
            Objects.requireNonNull(occurredAt, "Occurrence timestamp is required");
            if (signedAmountMinor == 0) {
                throw new IllegalArgumentException("Statement amounts cannot be zero");
            }
            if (currency == null || !currency.matches("[A-Z]{3}")) {
                throw new IllegalArgumentException("Currency must be an uppercase three-letter code");
            }
            narrative = normalizeText(narrative, 160, "Narrative");
            reference = normalizeText(reference, 80, "Reference");
        }

        public Direction direction() {
            return signedAmountMinor > 0 ? Direction.CREDIT : Direction.DEBIT;
        }

        public long absoluteAmountMinor() {
            return Math.abs(signedAmountMinor);
        }

        public LocalDate valueDate() {
            return occurredAt.atZone(ZoneOffset.UTC).toLocalDate();
        }
    }

    public record StatementQuery(
            UUID accountId,
            Instant fromInclusive,
            Instant toExclusive,
            Direction direction,
            String currency,
            String searchText,
            int pageSize,
            String pageToken) {}

    public record StatementPage(
            List<StatementLine> entries,
            String nextPageToken,
            boolean hasMore,
            long creditTotalMinor,
            long debitTotalMinor,
            int totalEntries) {
        public StatementPage {
            entries = List.copyOf(entries);
        }
    }

    public record PeriodStatement(
            UUID accountId,
            LocalDate fromDate,
            LocalDate toDate,
            String currency,
            long openingBalanceMinor,
            long closingBalanceMinor,
            long creditsMinor,
            long debitsMinor,
            int entryCount,
            List<StatementLine> entries) {
        public PeriodStatement {
            entries = List.copyOf(entries);
        }
    }

    public StatementPage query(List<StatementLine> source, StatementQuery query) {
        Objects.requireNonNull(source, "Statement entries are required");
        Objects.requireNonNull(query, "Statement query is required");
        validateQuery(query);
        List<StatementLine> matching = source.stream()
                .filter(line -> line.accountId().equals(query.accountId()))
                .filter(line -> query.fromInclusive() == null || !line.occurredAt().isBefore(query.fromInclusive()))
                .filter(line -> query.toExclusive() == null || line.occurredAt().isBefore(query.toExclusive()))
                .filter(line -> query.direction() == null || line.direction() == query.direction())
                .filter(line -> query.currency() == null || line.currency().equals(query.currency()))
                .filter(line -> matchesSearch(line, query.searchText()))
                .sorted(Comparator.comparing(StatementLine::occurredAt).reversed()
                        .thenComparing(StatementLine::entryId))
                .toList();
        int offset = decodeOffset(query.pageToken(), matching.size());
        int end = Math.min(offset + query.pageSize(), matching.size());
        List<StatementLine> page = matching.subList(offset, end);
        long credits = page.stream()
                .filter(line -> line.direction() == Direction.CREDIT)
                .mapToLong(StatementLine::absoluteAmountMinor)
                .sum();
        long debits = page.stream()
                .filter(line -> line.direction() == Direction.DEBIT)
                .mapToLong(StatementLine::absoluteAmountMinor)
                .sum();
        boolean hasMore = end < matching.size();
        return new StatementPage(
                page,
                hasMore ? encodeOffset(end) : null,
                hasMore,
                credits,
                debits,
                matching.size());
    }

    public PeriodStatement createPeriodStatement(
            List<StatementLine> entries,
            UUID accountId,
            LocalDate fromDate,
            LocalDate toDate,
            String currency,
            long openingBalanceMinor) {
        Objects.requireNonNull(entries, "Statement entries are required");
        Objects.requireNonNull(accountId, "Account identifier is required");
        Objects.requireNonNull(fromDate, "Period start date is required");
        Objects.requireNonNull(toDate, "Period end date is required");
        if (toDate.isBefore(fromDate)) {
            throw new IllegalArgumentException("Statement end date precedes start date");
        }
        if (openingBalanceMinor < 0) {
            throw new IllegalArgumentException("Opening balance cannot be negative");
        }
        List<StatementLine> periodEntries = entries.stream()
                .filter(line -> line.accountId().equals(accountId))
                .filter(line -> line.currency().equals(currency))
                .filter(line -> !line.valueDate().isBefore(fromDate) && !line.valueDate().isAfter(toDate))
                .sorted(Comparator.comparing(StatementLine::occurredAt)
                        .thenComparing(StatementLine::entryId))
                .toList();
        long credits = 0;
        long debits = 0;
        for (StatementLine line : periodEntries) {
            if (line.direction() == Direction.CREDIT) {
                credits = Math.addExact(credits, line.absoluteAmountMinor());
            } else {
                debits = Math.addExact(debits, line.absoluteAmountMinor());
            }
        }
        long closing = Math.addExact(Math.addExact(openingBalanceMinor, credits), -debits);
        if (closing < 0) {
            throw new IllegalStateException("Statement activity produces a negative balance");
        }
        return new PeriodStatement(
                accountId,
                fromDate,
                toDate,
                currency,
                openingBalanceMinor,
                closing,
                credits,
                debits,
                periodEntries.size(),
                periodEntries);
    }

    public byte[] toCsv(PeriodStatement statement) {
        Objects.requireNonNull(statement, "Statement is required");
        StringBuilder csv = new StringBuilder();
        csv.append("date,description,reference,direction,amount,currency,transaction_id\n");
        for (StatementLine line : statement.entries()) {
            csv.append(csv(line.valueDate().toString())).append(',')
                    .append(csv(line.narrative())).append(',')
                    .append(csv(line.reference())).append(',')
                    .append(line.direction()).append(',')
                    .append(line.absoluteAmountMinor()).append(',')
                    .append(csv(line.currency())).append(',')
                    .append(csv(line.transactionId().toString())).append('\n');
        }
        return csv.toString().getBytes(StandardCharsets.UTF_8);
    }

    public List<StatementLine> validateAndCopy(List<StatementLine> entries) {
        if (entries == null) {
            throw new IllegalArgumentException("Statement entries are required");
        }
        List<StatementLine> copy = new ArrayList<>(entries.size());
        for (StatementLine line : entries) {
            if (line == null) {
                throw new IllegalArgumentException("Statement cannot contain null entries");
            }
            copy.add(line);
        }
        return List.copyOf(copy);
    }

    private static void validateQuery(StatementQuery query) {
        Objects.requireNonNull(query.accountId(), "Account identifier is required");
        if (query.pageSize() < 1 || query.pageSize() > 200) {
            throw new IllegalArgumentException("Page size must be between 1 and 200");
        }
        if (query.fromInclusive() != null && query.toExclusive() != null
                && !query.fromInclusive().isBefore(query.toExclusive())) {
            throw new IllegalArgumentException("Statement start must be before end");
        }
        if (query.currency() != null && !query.currency().matches("[A-Z]{3}")) {
            throw new IllegalArgumentException("Currency filter must be a three-letter uppercase code");
        }
        if (query.searchText() != null && query.searchText().length() > 100) {
            throw new IllegalArgumentException("Search text exceeds 100 characters");
        }
    }

    private static boolean matchesSearch(StatementLine line, String searchText) {
        if (searchText == null || searchText.isBlank()) {
            return true;
        }
        String term = searchText.trim().toLowerCase();
        return line.narrative().toLowerCase().contains(term)
                || line.reference().toLowerCase().contains(term)
                || line.transactionId().toString().contains(term);
    }

    private static String encodeOffset(int offset) {
        return Base64.getUrlEncoder().withoutPadding()
                .encodeToString(Integer.toString(offset).getBytes(StandardCharsets.UTF_8));
    }

    private static int decodeOffset(String token, int resultSize) {
        if (token == null || token.isBlank()) {
            return 0;
        }
        try {
            int offset = Integer.parseInt(new String(
                    Base64.getUrlDecoder().decode(token), StandardCharsets.UTF_8));
            if (offset < 0 || offset > resultSize) {
                throw new IllegalArgumentException("Statement page token is outside the result set");
            }
            return offset;
        } catch (IllegalArgumentException exception) {
            throw new IllegalArgumentException("Statement page token is invalid", exception);
        }
    }

    private static String csv(String value) {
        String safe = value == null ? "" : value;
        return "\"" + safe.replace("\"", "\"\"") + "\"";
    }

    private static String normalizeText(String value, int maximumLength, String label) {
        String normalized = value == null ? "" : value.strip();
        if (normalized.length() > maximumLength) {
            throw new IllegalArgumentException(label + " exceeds " + maximumLength + " characters");
        }
        return normalized;
    }
}
