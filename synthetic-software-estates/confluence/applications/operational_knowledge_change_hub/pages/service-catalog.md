# Operational Knowledge and Change Hub — operating control

## Purpose

Publishes governed runbooks and change records linked to incident, service and release ownership.

## Functional areas

- **1. Runbook lifecycle and approvals:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.
- **2. Change impact links:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.
- **3. Incident learning records:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.
- **4. Search metadata and ownership:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.

## Decision controls

- 1. Reject a request without a stable Service identifier.
- 2. Load the authoritative Runbook state; never infer a missing status.
- 3. Apply effective-dated policy using the business event timestamp, not processing time.
- 4. Require the caller's role to match the requested state transition.
- 5. Persist decision, reason code, actor and correlation identifier atomically.
- 6. Publish an idempotent downstream event only after the transaction commits.
- 7. Route uncertain or contradictory evidence to an owned exception queue.

## Operating measures

| Measure | Target | Escalation |
|---|---:|---|
| Complete first-pass records | >= 98% | Below target for 2 periods |
| Unowned exceptions | 0 | Immediate |
| Reconciliation variance | 0.00 | Block downstream publish |
| Audit event completeness | 100% | Block close |
