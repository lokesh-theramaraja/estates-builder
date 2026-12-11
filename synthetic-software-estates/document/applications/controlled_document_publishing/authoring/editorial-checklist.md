# Controlled Document Publishing — operating control

## Purpose

Controls policy drafting, review, versioning, accessibility checks and publication across regulated business units.

## Functional areas

- **1. Authoring and metadata validation:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.
- **2. Review routing and sign-off:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.
- **3. Version and retention control:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.
- **4. Accessible publication and distribution:** define owner, entry criteria, decision evidence, exit state, exception routing and audit record.

## Decision controls

- 1. Reject a request without a stable Document identifier.
- 2. Load the authoritative Revision state; never infer a missing status.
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
