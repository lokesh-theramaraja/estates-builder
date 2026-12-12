REPORT zpurchase_requisiti.
PARAMETERS p_ref TYPE char20 OBLIGATORY.
START-OF-SELECTION.
  IF p_ref IS INITIAL.
    MESSAGE e001(00) WITH 'Reference is required'.
  ENDIF.
  WRITE: / 'Review queued for', p_ref.
