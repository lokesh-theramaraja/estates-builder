package com.meridian.lending.service;

import com.meridian.lending.domain.LoanApplication;
import com.meridian.lending.integration.CustomerLookupClient;
import com.meridian.lending.repository.LoanApplicationRepository;
import java.math.BigDecimal;
import java.util.UUID;

public class LoanApplicationService {
    private final LoanApplicationRepository repository;
    private final CustomerLookupClient customerLookup;

    public LoanApplicationService(LoanApplicationRepository repository, CustomerLookupClient customerLookup) {
        this.repository = repository;
        this.customerLookup = customerLookup;
    }

    public LoanApplication create(UUID customerId, BigDecimal amount, int termMonths) {
        if (!customerLookup.customerExists(customerId)) throw new IllegalArgumentException("Customer does not exist");
        LoanApplication application = new LoanApplication(UUID.randomUUID(), customerId, amount, termMonths);
        return repository.save(application);
    }

    public LoanApplication submit(UUID id) {
        LoanApplication application = get(id);
        application.submit();
        application.beginReview();
        return repository.save(application);
    }

    public LoanApplication decide(UUID id, boolean approve, String reason) {
        LoanApplication application = get(id);
        if (approve) application.approve(reason);
        else application.decline(reason);
        return repository.save(application);
    }

    public LoanApplication get(UUID id) {
        return repository.findById(id).orElseThrow(() -> new IllegalArgumentException("Loan application does not exist"));
    }
}
