package com.meridian.accounts.service;

import com.meridian.accounts.domain.Customer;
import com.meridian.accounts.repository.CustomerRepository;
import java.util.UUID;

public class CustomerService {
    private final CustomerRepository repository;

    public CustomerService(CustomerRepository repository) {
        this.repository = repository;
    }

    public Customer register(String fullName, String email) {
        Customer customer = new Customer(UUID.randomUUID(), fullName, email);
        return repository.save(customer);
    }

    public Customer get(UUID id) {
        return repository.findById(id).orElseThrow(() -> new IllegalArgumentException("Customer does not exist"));
    }

    public Customer activate(UUID id) {
        Customer customer = get(id);
        customer.activate();
        return repository.save(customer);
    }
}
