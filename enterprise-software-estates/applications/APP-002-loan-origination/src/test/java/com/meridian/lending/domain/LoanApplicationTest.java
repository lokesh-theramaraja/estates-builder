package com.meridian.lending.domain;

import org.junit.Test;
import java.math.BigDecimal;
import java.util.UUID;
import static org.junit.Assert.*;

public class LoanApplicationTest {
    @Test
    public void validApplicationFollowsSubmissionStates() {
        LoanApplication application = new LoanApplication(
            UUID.randomUUID(),
            UUID.randomUUID(),
            new BigDecimal("25000"),
            36
        );
        application.submit();
        application.beginReview();
        application.approve("Debt-to-income ratio within policy");
        assertEquals(LoanStatus.APPROVED, application.getStatus());
    }

    @Test
    public void amountOutsideLimitsIsRejected() {
        try {
            new LoanApplication(UUID.randomUUID(), UUID.randomUUID(), new BigDecimal("999"), 36);
            fail("Expected validation failure");
        } catch (IllegalArgumentException expected) {
            assertTrue(expected.getMessage().contains("1000"));
        }
    }

    @Test
    public void declineRequiresReason() {
        LoanApplication application = new LoanApplication(
            UUID.randomUUID(), UUID.randomUUID(), new BigDecimal("10000"), 24
        );
        application.submit();
        application.beginReview();
        try {
            application.decline(" ");
            fail("Expected validation failure");
        } catch (IllegalArgumentException expected) {
            assertEquals(LoanStatus.UNDER_REVIEW, application.getStatus());
        }
    }
}
