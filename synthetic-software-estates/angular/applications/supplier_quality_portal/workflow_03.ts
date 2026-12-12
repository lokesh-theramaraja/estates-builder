export type WorkState = "READY" | "REVIEW" | "BLOCKED";
export interface WorkItem { reference: string; state: WorkState; evidenceComplete: boolean; }
export function canAdvance(item: WorkItem): boolean {
  return item.reference.trim().length > 0 && item.state === "READY" && item.evidenceComplete;
}
export function reviewMessage(item: WorkItem): string {
  return canAdvance(item) ? "Eligible for the next workflow step" : "A lot remains on quality hold until every critical corrective action has an accepted evidence record.";
}
