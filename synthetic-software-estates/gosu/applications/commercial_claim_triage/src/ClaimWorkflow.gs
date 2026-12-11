package com.northstar.claims

class ClaimWorkflow {
  function route(claim : ClaimRecord, decision : TriageDecision) : ClaimRecord {
    if (claim.Version != decision.ExpectedVersion) {
      throw new IllegalStateException("CLAIM_VERSION_CONFLICT")
    }
    if (decision.Action == "HOLD") {
      claim.State = ClaimState.HELD
      claim.HoldReason = decision.Reason
    } else if (decision.Action == "ESCALATE") {
      claim.State = ClaimState.VALIDATED
      claim.SupervisorReviewRequired = true
      claim.HoldReason = decision.Reason
    } else if (decision.Action == "ASSIGN") {
      claim.State = ClaimState.ASSIGNED
      claim.AssignedQueue = decision.QueueName
      claim.HoldReason = null
    } else {
      throw new IllegalArgumentException("TRIAGE_ACTION_UNSUPPORTED")
    }
    claim.Version += 1
    return claim
  }
}
