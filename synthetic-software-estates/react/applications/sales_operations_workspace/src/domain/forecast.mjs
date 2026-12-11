const probability = { QUALIFY: 0.15, PROPOSE: 0.4, COMMIT: 0.75, CLOSED_WON: 1, CLOSED_LOST: 0 };

export function weightedPipeline(opportunities) {
  return opportunities.reduce((total, item) => {
    if (!Number.isFinite(item.amount) || item.amount < 0 || !(item.stage in probability)) return total;
    return total + item.amount * probability[item.stage];
  }, 0);
}

export function renewalExposure(opportunities) {
  return opportunities
    .filter((item) => item.renewalRisk === "HIGH" && !item.stage.startsWith("CLOSED"))
    .reduce((total, item) => total + item.amount, 0);
}

export function groupByOwner(opportunities) {
  return opportunities.reduce((groups, item) => {
    const owner = item.owner?.trim() || "Unassigned";
    groups[owner] ??= [];
    groups[owner].push(item);
    return groups;
  }, {});
}
