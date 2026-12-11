CREATE OR REPLACE PACKAGE maintenance_rules AS
  FUNCTION validate_request(p_asset_id IN VARCHAR2,
                            p_requested_date IN DATE,
                            p_risk_score IN NUMBER) RETURN VARCHAR2;
  FUNCTION calculate_priority(p_risk_score IN NUMBER,
                              p_service_impact IN NUMBER,
                              p_days_open IN NUMBER) RETURN PLS_INTEGER;
  FUNCTION may_close(p_state IN VARCHAR2,
                     p_inspection_passed IN CHAR,
                     p_approver_role IN VARCHAR2) RETURN BOOLEAN;
END maintenance_rules;
/
CREATE OR REPLACE PACKAGE BODY maintenance_rules AS
  FUNCTION validate_request(p_asset_id IN VARCHAR2,
                            p_requested_date IN DATE,
                            p_risk_score IN NUMBER) RETURN VARCHAR2 IS
  BEGIN
    IF TRIM(p_asset_id) IS NULL THEN RETURN 'ASSET_REQUIRED'; END IF;
    IF p_requested_date IS NULL OR p_requested_date < TRUNC(SYSDATE) THEN
      RETURN 'DATE_INVALID';
    END IF;
    IF p_risk_score IS NULL OR p_risk_score NOT BETWEEN 0 AND 100 THEN
      RETURN 'RISK_OUT_OF_RANGE';
    END IF;
    RETURN 'VALID';
  END;

  FUNCTION calculate_priority(p_risk_score IN NUMBER,
                              p_service_impact IN NUMBER,
                              p_days_open IN NUMBER) RETURN PLS_INTEGER IS
    l_score NUMBER;
  BEGIN
    IF p_risk_score IS NULL OR p_service_impact IS NULL OR p_days_open IS NULL THEN
      RETURN 0;
    END IF;
    l_score := p_risk_score * 2 + p_service_impact * 3 + p_days_open;
    RETURN LEAST(100, GREATEST(0, TRUNC(l_score)));
  END;

  FUNCTION may_close(p_state IN VARCHAR2,
                     p_inspection_passed IN CHAR,
                     p_approver_role IN VARCHAR2) RETURN BOOLEAN IS
  BEGIN
    RETURN p_state = 'INSPECTED'
       AND p_inspection_passed = 'Y'
       AND p_approver_role IN ('FACILITIES_MANAGER', 'SAFETY_OFFICER');
  END;
END maintenance_rules;
/
