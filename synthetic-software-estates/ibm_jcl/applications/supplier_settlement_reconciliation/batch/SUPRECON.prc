//SUPRECON.PRC  SUPPLIER SETTLEMENT RECONCILIATION PROCEDURE
//  Purpose: validate inputs, match approved invoices, and isolate exceptions
//  Restart: resume from VALIDOUT only after control totals reconcile
SUPPLIER_VALIDATE
  IF CONTROL_TOTALS_VALID THEN
    SUPPLY_MATCH
  ELSE
    SUPPLY_ALERT
  ENDIF
