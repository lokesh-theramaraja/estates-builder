//GLCLOSE.PRC  FINANCIAL CLOSE CONTROL PROCEDURE
//  Purpose: enforce close sequencing and halt after validation failure
//  Inputs:  DAILY ledger dataset
//  Outputs: CLOSE dataset and validation report
GL_CLOSE_CALC
  IF RC <= 4 THEN
    GL_VALIDATE
  ELSE
    ABEND(GLCLOSE-CALC-FAILED)
  ENDIF
