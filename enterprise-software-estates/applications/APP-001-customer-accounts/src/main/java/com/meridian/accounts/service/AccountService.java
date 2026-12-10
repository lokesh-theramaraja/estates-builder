package com.meridian.accounts.service;

import com.meridian.accounts.domain.Account;
import com.meridian.accounts.domain.AccountType;
import com.meridian.accounts.repository.AccountRepository;
import com.meridian.accounts.repository.CustomerRepository;
import java.math.BigDecimal;
import java.util.UUID;

public class AccountService {
    private final AccountRepository accounts;
    private final CustomerRepository customers;

    public AccountService(AccountRepository accounts, CustomerRepository customers) {
        this.accounts = accounts;
        this.customers = customers;
    }

    public Account open(UUID customerId, AccountType type) {
        if (!customers.findById(customerId).isPresent()) throw new IllegalArgumentException("Customer does not exist");
        String accountNumber = "MFG" + System.currentTimeMillis();
        Account account = new Account(UUID.randomUUID(), customerId, accountNumber, type);
        account.activate();
        return accounts.save(account);
    }

    public Account credit(UUID accountId, BigDecimal amount) {
        Account account = accounts.findById(accountId).orElseThrow(() -> new IllegalArgumentException("Account does not exist"));
        account.credit(amount);
        return accounts.save(account);
    }

    public Account debit(UUID accountId, BigDecimal amount) {
        Account account = accounts.findById(accountId).orElseThrow(() -> new IllegalArgumentException("Account does not exist"));
        account.debit(amount);
        return accounts.save(account);
    }

    public void close(UUID accountId) {
        Account account = accounts.findById(accountId).orElseThrow(() -> new IllegalArgumentException("Account does not exist"));
        account.close();
        accounts.save(account);
    }
}
