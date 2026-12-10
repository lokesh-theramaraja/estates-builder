package com.meridian.accounts.action;

import com.meridian.accounts.domain.Customer;
import com.meridian.accounts.repository.InMemoryCustomerRepository;
import com.meridian.accounts.service.CustomerService;
import com.opensymphony.xwork2.ActionSupport;
import java.util.HashMap;
import java.util.Map;

public class CustomerAction extends ActionSupport {
    private static final CustomerService SERVICE = new CustomerService(new InMemoryCustomerRepository());
    private String fullName;
    private String email;
    private Map<String, Object> response = new HashMap<>();

    public String execute() {
        try {
            Customer customer = SERVICE.register(fullName, email);
            response.put("id", customer.getId());
            response.put("status", customer.getStatus());
            return SUCCESS;
        } catch (IllegalArgumentException e) {
            response.put("error", e.getMessage());
            return ERROR;
        }
    }

    public void setFullName(String fullName) { this.fullName = fullName; }
    public void setEmail(String email) { this.email = email; }
    public Map<String, Object> getResponse() { return response; }
}
