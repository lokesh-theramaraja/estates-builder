package com.aurelia.ledger;

import static org.junit.jupiter.api.Assertions.*;
import java.util.UUID;
import org.junit.jupiter.api.Test;

class LedgerServiceTest {
    private LedgerService ledgerWithAccounts(UUID[] ids) {
        LedgerService ledger = new LedgerService();
        UUID customer = UUID.randomUUID();
        ledger.addCustomer(new LedgerService.Customer(customer, "Sample Customer", "ACTIVE"));
        ledger.addAccount(new LedgerService.Account(ids[0], customer, "USD", 10_000, "OPEN"));
        ledger.addAccount(new LedgerService.Account(ids[1], customer, "USD", 2_000, "OPEN"));
        return ledger;
    }

    @Test
    void transferIsBalancedAndIdempotent() {
        UUID debit = UUID.randomUUID(), credit = UUID.randomUUID(), transaction = UUID.randomUUID();
        LedgerService ledger = ledgerWithAccounts(new UUID[]{debit, credit});
        UUID customer = ledger.getAccount(debit).customerId();
        LedgerService.Posting first = ledger.postTransfer("payment-1", transaction, customer, debit, credit, 1_500, "USD");
        LedgerService.Posting retry = ledger.postTransfer("payment-1", transaction, customer, debit, credit, 1_500, "USD");
        assertEquals(first, retry);
        assertEquals(8_500, ledger.getAccount(debit).availableBalanceMinor());
        assertEquals(3_500, ledger.getAccount(credit).availableBalanceMinor());
        var entries = ledger.getEntries(transaction);
        assertEquals(2, entries.size());
        assertEquals(0, entries.stream().mapToLong(LedgerService.LedgerEntry::signedAmountMinor).sum());
    }

    @Test
    void insufficientFundsLeaveBalancesUnchanged() {
        UUID debit = UUID.randomUUID(), credit = UUID.randomUUID();
        LedgerService ledger = ledgerWithAccounts(new UUID[]{debit, credit});
        assertThrows(IllegalStateException.class, () ->
            ledger.postTransfer("payment-2", UUID.randomUUID(), ledger.getAccount(debit).customerId(), debit, credit, 20_000, "USD"));
        assertEquals(10_000, ledger.getAccount(debit).availableBalanceMinor());
        assertEquals(2_000, ledger.getAccount(credit).availableBalanceMinor());
    }

    @Test
    void transferRejectsSourceAccountOwnedByAnotherCustomer() {
        UUID debit = UUID.randomUUID(), credit = UUID.randomUUID();
        LedgerService ledger = ledgerWithAccounts(new UUID[]{debit, credit});
        assertThrows(IllegalStateException.class, () ->
            ledger.postTransfer("payment-3", UUID.randomUUID(), UUID.randomUUID(), debit, credit, 100, "USD"));
        assertEquals(10_000, ledger.getAccount(debit).availableBalanceMinor());
    }
}
