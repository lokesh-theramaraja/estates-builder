package com.aurelia.ledger;

import static org.junit.jupiter.api.Assertions.*;

import java.time.Instant;
import java.time.LocalDate;
import java.time.ZoneId;
import java.util.List;
import java.util.UUID;
import org.junit.jupiter.api.Test;

class BankingOperationsTest {
    private static final Instant NOW = Instant.parse("2026-03-10T12:00:00Z");

    @Test
    void productCatalogExplainsEligibilityAndInterestEstimate() {
        AccountProductCatalog catalog = AccountProductCatalog.standardCatalog();
        AccountProductCatalog.Product saver = catalog.get("AUR_SAVER");

        assertTrue(saver.features().contains(AccountProductCatalog.Feature.INTEREST_BEARING));
        assertEquals(2_500, saver.annualInterestEstimateMinor(100_000));
        assertTrue(catalog.eligibleProducts(AccountProductCatalog.Segment.PERSONAL, "USD")
                .stream().anyMatch(product -> product.code().equals("AUR_SAVER")));

        var rejected = catalog.evaluate(new AccountProductCatalog.ProductApplication(
                "AUR_SAVER",
                AccountProductCatalog.Segment.SMALL_BUSINESS,
                "USD",
                100_000));
        assertFalse(rejected.eligible());
        assertTrue(rejected.reasons().contains("CUSTOMER_SEGMENT_NOT_ELIGIBLE"));
    }

    @Test
    void statementQueryPaginatesAndCreatesCsvWithEscapedFields() {
        UUID accountId = UUID.randomUUID();
        var entries = List.of(
                statementLine(accountId, 2_500, NOW, "Payroll, monthly", "REF-1"),
                statementLine(accountId, -499, NOW.minusSeconds(60), "Coffee \"shop\"", "REF-2"),
                statementLine(UUID.randomUUID(), -900, NOW, "Other account", "REF-3"));
        StatementService service = new StatementService();
        var firstPage = service.query(entries, new StatementService.StatementQuery(
                accountId, null, null, null, "USD", null, 1, null));
        assertEquals(2, firstPage.totalEntries());
        assertTrue(firstPage.hasMore());
        assertEquals(1, firstPage.entries().size());

        var secondPage = service.query(entries, new StatementService.StatementQuery(
                accountId, null, null, null, "USD", null, 1, firstPage.nextPageToken()));
        assertFalse(secondPage.hasMore());
        assertEquals(1, secondPage.entries().size());

        var period = service.createPeriodStatement(
                entries, accountId, LocalDate.parse("2026-03-10"), LocalDate.parse("2026-03-10"),
                "USD", 20_000);
        assertEquals(22_001, period.closingBalanceMinor());
        String csv = new String(service.toCsv(period), java.nio.charset.StandardCharsets.UTF_8);
        assertTrue(csv.contains("\"Payroll, monthly\""));
        assertTrue(csv.contains("\"Coffee \"\"shop\"\"\""));
    }

    @Test
    void customerProfileRequiresVersionedUpdatesAndValidKycTransitions() {
        CustomerProfileService service = new CustomerProfileService();
        UUID customerId = UUID.randomUUID();
        var profile = service.create(
                customerId,
                "Morgan Customer",
                "MORGAN@example.test",
                "+14155550123",
                address(),
                CustomerProfileService.CustomerSegment.PERSONAL,
                NOW);
        assertEquals("morgan@example.test", profile.email());
        var updated = service.update(
                customerId,
                new CustomerProfileService.ProfileUpdate(
                        "Morgan", null, null, null, profile.version()),
                "customer-self-service",
                NOW.plusSeconds(5));
        assertEquals(2, updated.version());
        assertEquals("Morgan", updated.preferredName());
        assertThrows(IllegalStateException.class, () -> service.update(
                customerId,
                new CustomerProfileService.ProfileUpdate("M", null, null, null, profile.version()),
                "customer-self-service",
                NOW.plusSeconds(6)));

        service.updateVerification(
                customerId, CustomerProfileService.VerificationStatus.PENDING, "kyc-intake", NOW.plusSeconds(7));
        assertEquals(
                CustomerProfileService.VerificationStatus.VERIFIED,
                service.updateVerification(
                        customerId, CustomerProfileService.VerificationStatus.VERIFIED,
                        "kyc-reviewer", NOW.plusSeconds(8)).verificationStatus());
        assertEquals(4, service.history(customerId).size());
    }

    @Test
    void holdsAreIdempotentAndExpireAtTheirDeadline() {
        AccountHoldService service = new AccountHoldService();
        UUID accountId = UUID.randomUUID();
        var request = new AccountHoldService.HoldRequest(
                accountId, "hold-0001", 1_000, "USD", "Card authorization", NOW.plusSeconds(60));
        var first = service.place(request, 5_000, NOW);
        var retry = service.place(request, 5_000, NOW.plusSeconds(1));
        assertEquals(first.holdId(), retry.holdId());
        assertEquals(1_000, service.totalActive(accountId, "USD", NOW.plusSeconds(2)));
        assertEquals(1, service.expireDue(NOW.plusSeconds(60)));
        assertEquals(AccountHoldService.HoldStatus.EXPIRED, service.get(first.holdId(), NOW.plusSeconds(60)).status());
        assertEquals(0, service.totalActive(accountId, "USD", NOW.plusSeconds(60)));
    }

    @Test
    void transferLimitsTrackUtcDayAndReverseReservation() {
        TransferLimitService service = new TransferLimitService(
                new TransferLimitService.LimitPolicy(5_000, 7_000, 3, 1_000, true));
        UUID customerId = UUID.randomUUID();
        var attempt = new TransferLimitService.TransferAttempt(
                customerId, "transfer-001", 2_000, "USD",
                TransferLimitService.TransferChannel.ONLINE, false, NOW);
        var decision = service.evaluate(attempt);
        assertTrue(decision.allowed());
        assertEquals(5_000, decision.remainingDailyMinor());
        assertThrows(IllegalStateException.class, () -> service.evaluate(new TransferLimitService.TransferAttempt(
                customerId, "transfer-001", 2_500, "USD",
                TransferLimitService.TransferChannel.ONLINE, false, NOW)));
        assertEquals(7_000, service.reverse(customerId, "transfer-001").remainingDailyMinor());
    }

    @Test
    void reconciliationReportsUnbalancedTransactionsPerCurrency() {
        LedgerReconciliationService service = new LedgerReconciliationService();
        UUID balancedId = UUID.randomUUID();
        UUID unbalancedId = UUID.randomUUID();
        var postings = List.of(
                line(balancedId, 2_000, "USD"),
                line(balancedId, -2_000, "USD"),
                line(unbalancedId, 1_500, "EUR"),
                line(unbalancedId, -1_000, "EUR"));
        var report = service.reconcile(postings, NOW);
        assertEquals(2, report.transactionsChecked());
        assertEquals(1, report.balancedTransactions());
        assertEquals(1, report.unbalancedTransactions());
        assertEquals(2, report.currencyTotals().size());
        assertEquals("TRANSACTION_UNBALANCED", report.issues().get(0).code());
    }

    private static StatementService.StatementLine statementLine(
            UUID accountId, long amount, Instant at, String narrative, String reference) {
        return new StatementService.StatementLine(
                UUID.randomUUID(), UUID.randomUUID(), accountId, at, amount, "USD", narrative, reference);
    }

    private static LedgerReconciliationService.PostingLine line(
            UUID transactionId, long amount, String currency) {
        return new LedgerReconciliationService.PostingLine(
                transactionId, UUID.randomUUID(), currency, amount, NOW);
    }

    private static CustomerProfileService.PostalAddress address() {
        return new CustomerProfileService.PostalAddress(
                "10 Market Street", "", "San Francisco", "CA", "94105", "US");
    }
}
