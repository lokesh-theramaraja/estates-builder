package com.northstar.claims

uses java.math.BigDecimal

class ClaimTriage {
  function validate(claim : ClaimRecord) : List<String> {
    var errors = new ArrayList<String>()
    if (claim.ClaimNumber == null or claim.ClaimNumber.trim().Empty) errors.add("CLAIM_REQUIRED")
    if (claim.EstimatedLoss == null or claim.EstimatedLoss < BigDecimal.ZERO) errors.add("LOSS_INVALID")
    if (claim.PolicyNumber == null or claim.PolicyNumber.trim().Empty) errors.add("POLICY_REQUIRED")
    if (claim.LossDate == null or claim.LossDate > Date.Today) errors.add("LOSS_DATE_INVALID")
    return errors
  }

  function assess(claim : ClaimRecord, coverage : CoverageRecord) : TriageDecision {
    var errors = validate(claim)
    if (errors.Count > 0) return TriageDecision.held(errors.first())
    if (!coverage.ActiveOn(claim.LossDate)) return TriageDecision.held("COVERAGE_INACTIVE")
    if (claim.EvidenceCount == 0) return TriageDecision.held("EVIDENCE_REQUIRED")
    if (claim.EstimatedLoss > coverage.AuthorityLimit) return TriageDecision.escalate("AUTHORITY_REVIEW")
    return TriageDecision.assign(coverage.AdjusterQueue, "COVERAGE_AND_AUTHORITY_PASSED")
  }

  function initialReserve(claim : ClaimRecord, deductible : BigDecimal) : BigDecimal {
    if (deductible < BigDecimal.ZERO) throw new IllegalArgumentException("DEDUCTIBLE_NEGATIVE")
    return claim.EstimatedLoss.subtract(deductible).max(BigDecimal.ZERO)
  }
}
