package com.aurelia.ledger;

import java.util.HashMap;
import java.util.Map;
import java.util.UUID;
import org.springframework.http.HttpStatus;
import org.springframework.web.server.ResponseStatusException;
import org.springframework.stereotype.Service;

@Service
public final class LedgerService {
    public record Customer(UUID customerId, String legalName, String status) {}
    public record Account(UUID accountId, UUID customerId, String currency, long availableBalanceMinor, String status) {}
    public record Posting(UUID transactionId, UUID customerId, UUID debitAccountId, UUID creditAccountId,
                          long amountMinor, String currency) {}
    public record LedgerEntry(UUID entryId, UUID transactionId, UUID accountId, long signedAmountMinor) {}

    private final Map<UUID, Customer> customers = new HashMap<>();
    private final Map<UUID, Account> accounts = new HashMap<>();
    private final Map<String, Posting> postingsByIdempotencyKey = new HashMap<>();
    private final Map<UUID, java.util.List<LedgerEntry>> entriesByTransaction = new HashMap<>();

    public synchronized void addCustomer(Customer customer) {
        customers.put(customer.customerId(), customer);
    }

    public synchronized void addAccount(Account account) {
        if (account.availableBalanceMinor() < 0) throw new IllegalArgumentException("Opening balance cannot be negative");
        Customer owner = customers.get(account.customerId());
        if (owner == null || !"ACTIVE".equals(owner.status())) throw new IllegalArgumentException("Active customer does not exist");
        if (accounts.containsKey(account.accountId())) throw new IllegalStateException("Account already exists");
        accounts.put(account.accountId(), account);
    }

    public synchronized Posting postTransfer(String idempotencyKey, UUID transactionId, UUID customerId, UUID debitId, UUID creditId,
                                               long amountMinor, String currency) {
        if (idempotencyKey == null || !idempotencyKey.matches("[A-Za-z0-9._:-]{8,80}"))
            throw new IllegalArgumentException("Idempotency key must be 8-80 letters, digits, or . _ : -");
        Posting prior = postingsByIdempotencyKey.get(idempotencyKey);
        if (prior != null) {
            if (prior.transactionId().equals(transactionId) && prior.customerId().equals(customerId)
                    && prior.debitAccountId().equals(debitId) && prior.creditAccountId().equals(creditId)
                    && prior.amountMinor() == amountMinor && prior.currency().equals(currency)) return prior;
            throw new IllegalStateException("Idempotency key reused for a different transfer");
        }
        if (debitId.equals(creditId)) throw new IllegalArgumentException("Accounts must be different");
        if (amountMinor <= 0) throw new IllegalArgumentException("Amount must be positive");
        Account debit = requireAccount(debitId);
        Account credit = requireAccount(creditId);
        if (!debit.customerId().equals(customerId)) throw new IllegalStateException("Source account is not owned by customer");
        if (!"OPEN".equals(debit.status()) || !"OPEN".equals(credit.status()))
            throw new IllegalStateException("Both accounts must be open");
        if (!debit.currency().equals(currency) || !credit.currency().equals(currency))
            throw new IllegalArgumentException("Currency mismatch");
        if (debit.availableBalanceMinor() < amountMinor) throw new IllegalStateException("Insufficient funds");

        long newDebitBalance = debit.availableBalanceMinor() - amountMinor;
        long newCreditBalance = Math.addExact(credit.availableBalanceMinor(), amountMinor);
        Posting posting = new Posting(transactionId, customerId, debitId, creditId, amountMinor, currency);
        accounts.put(debitId, new Account(debit.accountId(), debit.customerId(), currency, newDebitBalance, debit.status()));
        accounts.put(creditId, new Account(credit.accountId(), credit.customerId(), currency, newCreditBalance, credit.status()));
        postingsByIdempotencyKey.put(idempotencyKey, posting);
        entriesByTransaction.put(transactionId, java.util.List.of(
                new LedgerEntry(UUID.randomUUID(), transactionId, debitId, -amountMinor),
                new LedgerEntry(UUID.randomUUID(), transactionId, creditId, amountMinor)));
        return posting;
    }

    public synchronized Customer getCustomer(UUID id) {
        Customer customer = customers.get(id);
        if (customer == null) throw new ResponseStatusException(HttpStatus.NOT_FOUND, "Customer does not exist");
        return customer;
    }

    public synchronized Account getAccount(UUID id) {
        return requireAccount(id);
    }

    public synchronized java.util.List<Account> getAccountsForCustomer(UUID customerId) {
        if (!customers.containsKey(customerId))
            throw new ResponseStatusException(HttpStatus.NOT_FOUND, "Customer does not exist");
        return accounts.values().stream()
                .filter(account -> account.customerId().equals(customerId) && "OPEN".equals(account.status()))
                .toList();
    }

    public synchronized java.util.List<LedgerEntry> getEntries(UUID transactionId) {
        return entriesByTransaction.getOrDefault(transactionId, java.util.List.of());
    }

    public synchronized Customer registerCustomer(UUID customerId, String legalName) {
        if (customerId == null || legalName == null || legalName.isBlank())
            throw new IllegalArgumentException("Customer identifier and legal name are required");
        if (customers.containsKey(customerId)) throw new IllegalStateException("Customer already exists");
        Customer customer = new Customer(customerId, legalName.trim(), "PENDING");
        customers.put(customerId, customer);
        return customer;
    }

    public synchronized Customer activateCustomer(UUID customerId) {
        Customer customer = getCustomer(customerId);
        if (!"PENDING".equals(customer.status())) throw new IllegalStateException("Only pending customers can be activated");
        Customer active = new Customer(customer.customerId(), customer.legalName(), "ACTIVE");
        customers.put(customerId, active);
        return active;
    }

    public synchronized Account openAccount(UUID accountId, UUID customerId, String currency, long openingBalanceMinor) {
        if (accountId == null || accounts.containsKey(accountId)) throw new IllegalArgumentException("Account identifier is invalid or already used");
        if (currency == null || !currency.matches("[A-Z]{3}")) throw new IllegalArgumentException("Currency must be a three-letter uppercase code");
        if (openingBalanceMinor < 0) throw new IllegalArgumentException("Opening balance cannot be negative");
        Customer customer = getCustomer(customerId);
        if (!"ACTIVE".equals(customer.status())) throw new IllegalStateException("Customer must be active to open an account");
        Account account = new Account(accountId, customerId, currency, openingBalanceMinor, "OPEN");
        accounts.put(accountId, account);
        return account;
    }

    private Account requireAccount(UUID id) {
        Account account = accounts.get(id);
        if (account == null) throw new ResponseStatusException(HttpStatus.NOT_FOUND, "Account does not exist");
        return account;
    }
}
