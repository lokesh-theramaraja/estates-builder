package com.meridian.lending.domain;

import java.math.BigDecimal;
import java.util.UUID;

public class LoanApplication {
    private final UUID id;
    private final UUID customerId;
    private final BigDecimal amount;
    private final int termMonths;
    private LoanStatus status = LoanStatus.DRAFT;
    private String decisionReason;

    public LoanApplication(UUID id, UUID customerId, BigDecimal amount, int termMonths) {
        if (customerId == null) throw new IllegalArgumentException("Customer is required");
        if (amount == null || amount.compareTo(new BigDecimal("1000")) < 0 || amount.compareTo(new BigDecimal("500000")) > 0)
            throw new IllegalArgumentException("Loan amount must be between 1000 and 500000");
        if (termMonths < 6 || termMonths > 360) throw new IllegalArgumentException("Term must be between 6 and 360 months");
        this.id = id;
        this.customerId = customerId;
        this.amount = amount;
        this.termMonths = termMonths;
    }

    public UUID getId() { return id; }
    public UUID getCustomerId() { return customerId; }
    public BigDecimal getAmount() { return amount; }
    public int getTermMonths() { return termMonths; }
    public LoanStatus getStatus() { return status; }
    public String getDecisionReason() { return decisionReason; }

    public void submit() {
        if (status != LoanStatus.DRAFT) throw new IllegalStateException("Only drafts can be submitted");
        status = LoanStatus.SUBMITTED;
    }

    public void beginReview() {
        if (status != LoanStatus.SUBMITTED) throw new IllegalStateException("Application must be submitted");
        status = LoanStatus.UNDER_REVIEW;
    }

    public void approve(String reason) {
        requireReview();
        status = LoanStatus.APPROVED;
        decisionReason = reason;
    }

    public void decline(String reason) {
        requireReview();
        if (reason == null || reason.trim().isEmpty()) throw new IllegalArgumentException("Decline reason is required");
        status = LoanStatus.DECLINED;
        decisionReason = reason.trim();
    }

    private void requireReview() {
        if (status != LoanStatus.UNDER_REVIEW) throw new IllegalStateException("Application must be under review");
    }
}
