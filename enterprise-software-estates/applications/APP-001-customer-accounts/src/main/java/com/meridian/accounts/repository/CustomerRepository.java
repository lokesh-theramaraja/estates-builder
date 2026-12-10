package com.meridian.accounts.repository;

import com.meridian.accounts.domain.Customer;
import java.util.Optional;
import java.util.UUID;

public interface CustomerRepository {
    Customer save(Customer customer);
    Optional<Customer> findById(UUID id);
}
