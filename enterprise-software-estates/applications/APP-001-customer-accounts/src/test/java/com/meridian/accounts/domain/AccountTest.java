package com.meridian.accounts.domain;

import org.junit.Test;
import java.math.BigDecimal;
import java.util.UUID;
import static org.junit.Assert.*;

public class AccountTest {
    @Test
    public void debitRejectsInsufficientFunds() {
        Account account = new Account(UUID.randomUUID(), UUID.randomUUID(), "MFG100", AccountType.CHECKING);
        account.activate();
        account.credit(new BigDecimal("100.00"));
        try {
            account.debit(new BigDecimal("100.01"));
            fail("Expected insufficient funds");
        } catch (IllegalStateException expected) {
            assertEquals(new BigDecimal("100.00"), account.getBalance());
        }
    }

    @Test
    public void accountCannotCloseWithBalance() {
        Account account = new Account(UUID.randomUUID(), UUID.randomUUID(), "MFG101", AccountType.SAVINGS);
        account.activate();
        account.credit(new BigDecimal("1.00"));
        try {
            account.close();
            fail("Expected account closure failure");
        } catch (IllegalStateException expected) {
            assertEquals(AccountStatus.ACTIVE, account.getStatus());
        }
    }
}
