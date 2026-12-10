package com.meridian.accounts.domain;

import java.math.BigDecimal;
import java.util.UUID;

public class Account {
    private final UUID id;
    private final UUID customerId;
    private final String accountNumber;
    private final AccountType type;
    private BigDecimal balance;
    private AccountStatus status = AccountStatus.PENDING;

    public Account(UUID id, UUID customerId, String accountNumber, AccountType type) {
        this.id = id;
        this.customerId = customerId;
        this.accountNumber = accountNumber;
        this.type = type;
        this.balance = BigDecimal.ZERO;
    }

    public UUID getId() { return id; }
    public UUID getCustomerId() { return customerId; }
    public String getAccountNumber() { return accountNumber; }
    public AccountType getType() { return type; }
    public BigDecimal getBalance() { return balance; }
    public AccountStatus getStatus() { return status; }

    public void activate() {
        if (status == AccountStatus.CLOSED) throw new IllegalStateException("Closed accounts cannot be activated");
        status = AccountStatus.ACTIVE;
    }

    public void credit(BigDecimal amount) {
        requireActive();
        if (amount == null || amount.compareTo(BigDecimal.ZERO) <= 0) throw new IllegalArgumentException("Credit amount must be positive");
        balance = balance.add(amount);
    }

    public void debit(BigDecimal amount) {
        requireActive();
        if (amount == null || amount.compareTo(BigDecimal.ZERO) <= 0) throw new IllegalArgumentException("Debit amount must be positive");
        if (balance.compareTo(amount) < 0) throw new IllegalStateException("Insufficient funds");
        balance = balance.subtract(amount);
    }

    public void close() {
        if (balance.compareTo(BigDecimal.ZERO) != 0) throw new IllegalStateException("Account balance must be zero before closure");
        status = AccountStatus.CLOSED;
    }

    private void requireActive() {
        if (status != AccountStatus.ACTIVE) throw new IllegalStateException("Account is not active");
    }
}
