package com.aurelia.ledger;

import java.util.Map;
import java.util.UUID;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.bind.annotation.ResponseStatus;

@RestController
public class LedgerController {
    public record CustomerRequest(UUID customerId, String legalName) {}
    public record AccountRequest(UUID accountId, UUID customerId, String currency, long openingBalanceMinor) {}
    public record PostingRequest(UUID transactionId, UUID customerId, UUID debitAccountId, UUID creditAccountId,
                                 long amountMinor, String currency) {}

    private final LedgerService ledger;

    public LedgerController(LedgerService ledger) {
        this.ledger = ledger;
    }

    @PostMapping("/internal/v1/customers")
    @ResponseStatus(HttpStatus.CREATED)
    public LedgerService.Customer registerCustomer(@RequestBody CustomerRequest request) {
        return ledger.registerCustomer(request.customerId(), request.legalName());
    }

    @PostMapping("/internal/v1/customers/{customerId}/activate")
    public LedgerService.Customer activateCustomer(@PathVariable UUID customerId) {
        return ledger.activateCustomer(customerId);
    }

    @PostMapping("/internal/v1/accounts")
    @ResponseStatus(HttpStatus.CREATED)
    public LedgerService.Account openAccount(@RequestBody AccountRequest request) {
        return ledger.openAccount(request.accountId(), request.customerId(), request.currency(), request.openingBalanceMinor());
    }

    @GetMapping("/v1/customers/{customerId}")
    public LedgerService.Customer getCustomer(@PathVariable UUID customerId) {
        return ledger.getCustomer(customerId);
    }

    @GetMapping("/v1/accounts/{accountId}")
    public LedgerService.Account getAccount(@PathVariable UUID accountId) {
        return ledger.getAccount(accountId);
    }

    @GetMapping("/v1/accounts")
    public java.util.List<LedgerService.Account> getCustomerAccounts(
            @org.springframework.web.bind.annotation.RequestParam UUID customerId) {
        return ledger.getAccountsForCustomer(customerId);
    }

    @PostMapping("/internal/v1/ledger/postings")
    @ResponseStatus(HttpStatus.CREATED)
    public LedgerService.Posting postTransfer(
            @RequestHeader("Idempotency-Key") String idempotencyKey,
            @RequestBody PostingRequest request) {
        return ledger.postTransfer(idempotencyKey, request.transactionId(), request.customerId(), request.debitAccountId(),
                request.creditAccountId(), request.amountMinor(), request.currency());
    }

    @org.springframework.web.bind.annotation.ExceptionHandler(IllegalArgumentException.class)
    @org.springframework.web.bind.annotation.ResponseStatus(HttpStatus.BAD_REQUEST)
    public Map<String, String> invalidRequest(IllegalArgumentException error) {
        return Map.of("error", error.getMessage());
    }

    @org.springframework.web.bind.annotation.ExceptionHandler(IllegalStateException.class)
    @org.springframework.web.bind.annotation.ResponseStatus(HttpStatus.CONFLICT)
    public Map<String, String> conflict(IllegalStateException error) {
        return Map.of("error", error.getMessage());
    }
}
