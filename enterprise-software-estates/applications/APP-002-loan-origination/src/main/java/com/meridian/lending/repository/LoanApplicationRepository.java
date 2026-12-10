package com.meridian.lending.repository;

import com.meridian.lending.domain.LoanApplication;
import java.util.Optional;
import java.util.UUID;

public interface LoanApplicationRepository {
    LoanApplication save(LoanApplication application);
    Optional<LoanApplication> findById(UUID id);
}
