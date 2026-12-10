package com.meridian.lending.repository;

import com.meridian.lending.domain.LoanApplication;
import java.util.Map;
import java.util.Optional;
import java.util.UUID;
import java.util.concurrent.ConcurrentHashMap;

public class InMemoryLoanApplicationRepository implements LoanApplicationRepository {
    private final Map<UUID, LoanApplication> applications = new ConcurrentHashMap<>();

    public LoanApplication save(LoanApplication application) {
        applications.put(application.getId(), application);
        return application;
    }

    public Optional<LoanApplication> findById(UUID id) {
        return Optional.ofNullable(applications.get(id));
    }
}
