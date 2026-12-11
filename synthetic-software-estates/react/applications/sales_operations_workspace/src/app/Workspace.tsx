import { weightedRevenue, type Opportunity } from "../domain/opportunity";

const currentQuarter: Opportunity[] = [
  { opportunityId: "OP-4721", accountName: "Pine Ridge Utilities", owner: "M. Chen", amount: 185000, stage: "COMMIT", renewalRisk: "LOW", closeDate: "2026-12-08", version: 3 },
  { opportunityId: "OP-4880", accountName: "Westline Foods", owner: "A. Patel", amount: 92000, stage: "PROPOSE", renewalRisk: "HIGH", closeDate: "2026-12-19", version: 2 },
  { opportunityId: "OP-4902", accountName: "Cedar Valley Health", owner: "R. Diaz", amount: 64000, stage: "QUALIFY", renewalRisk: "MEDIUM", closeDate: "2027-01-12", version: 1 },
];

export function Workspace() {
  const forecast = weightedRevenue(currentQuarter);
  return (
    <main>
      <h1>Sales operations workspace</h1>
      <p>Weighted quarter forecast: ${forecast.toLocaleString("en-US", { maximumFractionDigits: 0 })}</p>
      <ul>
        {currentQuarter.map((opportunity) => (
          <li key={opportunity.opportunityId}>
            {opportunity.accountName} — {opportunity.stage} — {opportunity.renewalRisk} renewal risk
          </li>
        ))}
      </ul>
    </main>
  );
}
