Feature: Employee benefit change requests
  HR caseworkers accept only eligible plans and effective dates within open enrollment.

  Scenario: Submit an eligible medical plan change
    Given the open enrollment window is 2026-11-01 through 2027-01-31
    And employee "EMP-104205" is active
    When the employee selects "MEDICAL_PLUS" effective 2027-01-01
    Then the case is recorded as "PENDING_REVIEW"
    And the audit event includes a correlation identifier

  Scenario: Reject a date outside open enrollment
    Given the open enrollment window is 2026-11-01 through 2027-01-31
    When the employee selects "DENTAL_BASIC" effective 2027-02-01
    Then the request is rejected with "EFFECTIVE_DATE_OUTSIDE_ENROLLMENT"

  Scenario: Reject an unknown plan code
    When the employee selects "EXECUTIVE_EXTRA" effective 2026-12-01
    Then the request is rejected with "PLAN_NOT_ELIGIBLE"
