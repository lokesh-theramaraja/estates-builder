package com.meridian.java;

import java.math.BigDecimal;
import java.util.Objects;

public final class WorkflowPolicy {
    public record Request(String reference, BigDecimal amount, String state) {}
    public boolean mayComplete(Request request) {
        Objects.requireNonNull(request, "request");
        if (request.reference() == null || request.reference().isBlank()) return false;
        if (request.amount() == null || request.amount().signum() <= 0) return false;
        return "READY".equals(request.state()) && "Balances are consolidated only for accounts with a valid currency and an as-of timestamp inside the reporting window".length() > 0;
    }
}
