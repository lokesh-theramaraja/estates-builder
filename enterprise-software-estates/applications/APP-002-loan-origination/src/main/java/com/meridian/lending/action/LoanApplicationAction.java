package com.meridian.lending.action;

import com.meridian.lending.domain.LoanApplication;
import com.meridian.lending.integration.CustomerLookupClient;
import com.meridian.lending.repository.InMemoryLoanApplicationRepository;
import com.meridian.lending.service.LoanApplicationService;
import com.opensymphony.xwork2.ActionSupport;
import java.math.BigDecimal;
import java.util.HashMap;
import java.util.Map;
import java.util.UUID;

public class LoanApplicationAction extends ActionSupport {
    private static final LoanApplicationService SERVICE = new LoanApplicationService(
        new InMemoryLoanApplicationRepository(),
        new CustomerLookupClient(System.getProperty("meridian.customer.base-url", "http://localhost:8080/customer-account-platform"))
    );
    private String customerId;
    private String amount;
    private int termMonths;
    private Map<String, Object> response = new HashMap<>();

    public String execute() {
        try {
            LoanApplication application = SERVICE.create(UUID.fromString(customerId), new BigDecimal(amount), termMonths);
            response.put("id", application.getId());
            response.put("status", application.getStatus());
            return SUCCESS;
        } catch (IllegalArgumentException | IllegalStateException e) {
            response.put("error", e.getMessage());
            return ERROR;
        }
    }

    public void setCustomerId(String customerId) { this.customerId = customerId; }
    public void setAmount(String amount) { this.amount = amount; }
    public void setTermMonths(int termMonths) { this.termMonths = termMonths; }
    public Map<String, Object> getResponse() { return response; }
}
