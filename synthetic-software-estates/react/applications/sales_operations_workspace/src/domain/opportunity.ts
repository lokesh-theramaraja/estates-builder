export type OpportunityStage = "QUALIFY" | "PROPOSE" | "COMMIT" | "CLOSED_WON" | "CLOSED_LOST";
export type RenewalRisk = "LOW" | "MEDIUM" | "HIGH";

export type Opportunity = {
  opportunityId: string;
  accountName: string;
  owner: string;
  amount: number;
  stage: OpportunityStage;
  renewalRisk: RenewalRisk;
  closeDate: string;
  version: number;
};

const stageProbability: Record<OpportunityStage, number> = {
  QUALIFY: 0.15,
  PROPOSE: 0.4,
  COMMIT: 0.75,
  CLOSED_WON: 1,
  CLOSED_LOST: 0,
};

export function validateOpportunity(opportunity: Opportunity): string[] {
  const errors: string[] = [];
  if (!opportunity.opportunityId.trim()) errors.push("OPPORTUNITY_ID_REQUIRED");
  if (!opportunity.accountName.trim()) errors.push("ACCOUNT_REQUIRED");
  if (!opportunity.owner.trim()) errors.push("OWNER_REQUIRED");
  if (!Number.isFinite(opportunity.amount) || opportunity.amount < 0) errors.push("AMOUNT_INVALID");
  if (Number.isNaN(Date.parse(opportunity.closeDate))) errors.push("CLOSE_DATE_INVALID");
  if (!Number.isInteger(opportunity.version) || opportunity.version < 1) errors.push("VERSION_INVALID");
  return errors;
}

export function weightedRevenue(opportunities: Opportunity[]): number {
  return opportunities.reduce((total, opportunity) => {
    if (validateOpportunity(opportunity).length > 0) return total;
    return total + opportunity.amount * stageProbability[opportunity.stage];
  }, 0);
}

export function renewalRiskScore(risk: RenewalRisk): number {
  return { LOW: 1, MEDIUM: 2, HIGH: 3 }[risk];
}

export function advanceStage(opportunity: Opportunity, nextStage: OpportunityStage, expectedVersion: number): Opportunity {
  if (opportunity.version !== expectedVersion) throw new Error("OPPORTUNITY_VERSION_CONFLICT");
  if (opportunity.stage === "CLOSED_WON" || opportunity.stage === "CLOSED_LOST") {
    throw new Error("OPPORTUNITY_ALREADY_CLOSED");
  }
  return { ...opportunity, stage: nextStage, version: opportunity.version + 1 };
}
