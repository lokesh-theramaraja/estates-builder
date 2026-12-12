package com.aurelia.ledger;

import static org.junit.jupiter.api.Assertions.*;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.LocalDate;
import java.util.HashSet;
import java.util.UUID;
import org.junit.jupiter.api.Test;

class LedgerScenarioCorpusTest {
    private static final ObjectMapper JSON = new ObjectMapper();

    @Test
    void everySettlementScenarioPreservesLedgerInvariants() throws Exception {
        var scenarios = Files.readAllLines(Path.of("testdata/ledger_scenarios.jsonl"));
        assertTrue(scenarios.size() >= 2_500, "scenario corpus must remain representative");
        var seen = new HashSet<String>();
        int posted = 0;
        int rejected = 0;

        for (String line : scenarios) {
            JsonNode row = JSON.readTree(line);
            String scenarioId = row.path("scenarioId").asText();
            assertTrue(seen.add(scenarioId), "duplicate scenario " + scenarioId);
            assertTrue(scenarioId.matches("LGR-[0-9]{6}"));
            UUID customerId = UUID.fromString(row.path("customerId").asText());
            UUID debitId = UUID.fromString(row.path("debitAccountId").asText());
            UUID creditId = UUID.fromString(row.path("creditAccountId").asText());
            UUID transactionId = UUID.fromString(row.path("transactionId").asText());
            long amount = row.path("amountMinor").asLong();
            String currency = row.path("currency").asText();
            String expected = row.path("expectedOutcome").asText();
            assertTrue(amount > 0);
            assertTrue(currency.matches("[A-Z]{3}"));
            assertEquals(2026, LocalDate.parse(row.path("businessDate").asText()).getYear());
            assertTrue(row.path("idempotencyKey").asText().matches("[A-Za-z0-9._:-]{8,80}"));
            assertFalse(row.path("channel").asText().isBlank());
            assertFalse(row.path("purpose").asText().isBlank());

            LedgerService service = new LedgerService();
            service.addCustomer(new LedgerService.Customer(customerId, "Scenario Customer", "ACTIVE"));
            service.addAccount(new LedgerService.Account(
                    debitId, customerId, row.path("debitCurrency").asText(),
                    row.path("debitOpeningMinor").asLong(), row.path("debitStatus").asText()));
            service.addAccount(new LedgerService.Account(
                    creditId, UUID.fromString(row.path("creditCustomerId").asText()),
                    row.path("creditCurrency").asText(), row.path("creditOpeningMinor").asLong(),
                    row.path("creditStatus").asText()));
            long debitBefore = service.getAccount(debitId).availableBalanceMinor();
            long creditBefore = service.getAccount(creditId).availableBalanceMinor();
            String key = row.path("idempotencyKey").asText();
            String actual;

            try {
                var posting = service.postTransfer(
                        key, transactionId, customerId, debitId, creditId, amount, currency);
                actual = "POSTED";
                assertEquals(amount, posting.amountMinor());
                assertEquals(posting, service.postTransfer(
                        key, transactionId, customerId, debitId, creditId, amount, currency));
                var entries = service.getEntries(transactionId);
                assertEquals(2, entries.size());
                assertEquals(0, entries.stream().mapToLong(LedgerService.LedgerEntry::signedAmountMinor).sum());
                assertEquals(debitBefore - amount, service.getAccount(debitId).availableBalanceMinor());
                assertEquals(Math.addExact(creditBefore, amount), service.getAccount(creditId).availableBalanceMinor());
                posted++;
            } catch (IllegalStateException | IllegalArgumentException exception) {
                actual = exception.getMessage().contains("Insufficient funds")
                        ? "INSUFFICIENT_FUNDS"
                        : exception.getMessage().contains("open")
                                ? "ACCOUNT_NOT_OPEN"
                                : "CURRENCY_MISMATCH";
                assertEquals(debitBefore, service.getAccount(debitId).availableBalanceMinor());
                assertEquals(creditBefore, service.getAccount(creditId).availableBalanceMinor());
                assertTrue(service.getEntries(transactionId).isEmpty());
                rejected++;
            }
            assertEquals(expected, actual, scenarioId);
        }

        assertTrue(posted > 1_500);
        assertTrue(rejected > 100);
        assertEquals(scenarios.size(), seen.size());
    }
}
