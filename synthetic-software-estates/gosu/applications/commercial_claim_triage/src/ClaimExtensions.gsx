package com.northstar.claims

enhancement ClaimRecordEnhancement : ClaimRecord {
  function isLargeLoss(threshold : BigDecimal) : boolean {
    return EstimatedLoss != null and EstimatedLoss >= threshold
  }

  function needsEvidenceReview() : boolean {
    return EvidenceCount == 0 or EvidenceCount < RequiredEvidenceCount
  }

  function canClose() : boolean {
    return State == ClaimState.SETTLED and OpenRecoveryCount == 0
  }
}
