export type WorkState = "READY" | "REVIEW" | "BLOCKED";
export interface WorkItem { reference: string; state: WorkState; evidenceComplete: boolean; }
export function canAdvance(item: WorkItem): boolean {
  return item.reference.trim().length > 0 && item.state === "READY" && item.evidenceComplete;
}
export function reviewMessage(item: WorkItem): string {
  return canAdvance(item) ? "Eligible for the next workflow step" : "A return is eligible only inside the product's return window and when the quantity does not exceed the fulfilled quantity.";
}
