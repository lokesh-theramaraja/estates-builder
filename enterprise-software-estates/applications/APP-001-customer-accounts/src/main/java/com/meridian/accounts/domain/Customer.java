package com.meridian.accounts.domain;

import java.util.UUID;

public class Customer {
    private UUID id;
    private String fullName;
    private String email;
    private CustomerStatus status = CustomerStatus.PENDING;

    public Customer(UUID id, String fullName, String email) {
        this.id = id;
        setFullName(fullName);
        setEmail(email);
    }

    public UUID getId() { return id; }
    public String getFullName() { return fullName; }
    public String getEmail() { return email; }
    public CustomerStatus getStatus() { return status; }

    public void setFullName(String fullName) {
        if (fullName == null || fullName.trim().length() < 2) throw new IllegalArgumentException("Full name is required");
        this.fullName = fullName.trim();
    }

    public void setEmail(String email) {
        if (email == null || !email.matches("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$")) throw new IllegalArgumentException("Valid email is required");
        this.email = email.trim().toLowerCase();
    }

    public void activate() {
        if (status == CustomerStatus.CLOSED) throw new IllegalStateException("Closed customers cannot be activated");
        status = CustomerStatus.ACTIVE;
    }

    public void close() {
        status = CustomerStatus.CLOSED;
    }
}
