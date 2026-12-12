//DATAFEED.PRC  SECURE DATA TRANSFER CONTROL PROCEDURE
//  Purpose: copy one approved inbound dataset to the outbound feed
//  Authorization: production-data-transfer
DATASET_VALIDATE
  IF SOURCE EXISTS AND TARGET NOT LOCKED THEN
    IEBGENER_COPY
  ELSE
    ABEND(DATAFEED-LOCKED-OR-MISSING)
  ENDIF
