export default function PipelineBoard({ opportunities = [] }) {
  const open = opportunities.filter((item) => !item.stage.startsWith("CLOSED"));
  const atRisk = open.filter((item) => item.renewalRisk === "HIGH");
  return (
    <section aria-label="Opportunity pipeline">
      <h2>Quarter pipeline</h2>
      <p>{open.length} open opportunities · {atRisk.length} high-risk renewals</p>
      <ol>
        {open.map((item) => (
          <li key={item.opportunityId}>
            <strong>{item.accountName}</strong> — {item.stage} — {item.owner}
          </li>
        ))}
      </ol>
    </section>
  );
}
