export async function createRenewalTask(opportunity, fetcher = fetch) {
  if (!opportunity.opportunityId || !opportunity.owner) {
    throw new Error("OPPORTUNITY_AND_OWNER_REQUIRED");
  }
  const response = await fetcher("/api/renewals", {
    method: "POST",
    headers: { "content-type": "application/json" },
    body: JSON.stringify({
      opportunityId: opportunity.opportunityId,
      accountName: opportunity.accountName,
      owner: opportunity.owner,
      dueDate: opportunity.closeDate,
    }),
  });
  if (!response.ok) throw new Error(`RENEWAL_API_FAILED_${response.status}`);
  return response.json();
}

export function renewalTaskKey(opportunityId, renewalPeriod) {
  if (!opportunityId || !renewalPeriod) throw new Error("RENEWAL_KEY_PARTS_REQUIRED");
  return `${opportunityId}:${renewalPeriod}`;
}
