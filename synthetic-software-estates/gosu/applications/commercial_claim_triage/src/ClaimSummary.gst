<%@ params(claim : ClaimRecord, coverage : CoverageRecord) %>
<h1>Commercial claim ${claim.ClaimNumber}</h1>
<dl>
  <dt>Policy</dt><dd>${claim.PolicyNumber}</dd>
  <dt>Loss date</dt><dd>${claim.LossDate}</dd>
  <dt>Estimated loss</dt><dd>${claim.EstimatedLoss}</dd>
  <dt>Coverage</dt><dd>${coverage.ActiveOn(claim.LossDate) ? "Active" : "Inactive"}</dd>
  <dt>Evidence items</dt><dd>${claim.EvidenceCount}</dd>
  <dt>Assignment status</dt><dd>${claim.State}</dd>
</dl>
