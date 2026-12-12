import React from "react";

type Props = { reference: string; state: "READY" | "REVIEW" | "BLOCKED" };
export function WorkflowCard({ reference, state }: Props) {
  const canAdvance = reference.trim().length > 0 && state === "READY";
  return <section aria-label="Returns Authorization Portal"><h2>{reference}</h2><p>{state}</p>
    <button disabled={!canAdvance}>Advance review</button></section>;
}
