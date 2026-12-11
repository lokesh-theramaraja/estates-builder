# CivicLine Natural Government Estate

Software AG Natural estate for citizen records and benefits. `.nat`, `.nsn`, `.nsp`, and `.nss` source demonstrate mainframe-compatible government services.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-281 | Citizen Records | Government | Natural |
| APP-282 | Benefits Administration | Government | Natural |
| APP-710 | Public Benefits Eligibility Casework | Public services | Software AG Natural, Adabas, batch and online transaction processing |

## Platform Notes

Citizen Records demonstrates identifier-based lookup; Benefits Administration validates a request before calling an eligibility subprogram. Define the data areas and called program in the target Natural environment.

## Enterprise Context

**Business purpose:** Determines household benefit eligibility and maintains a reviewable case decision history.

**Functional areas:** Application intake and household checks, Income and asset assessment, Eligibility and entitlement calculation, Renewal, appeal and audit.

**Enterprise dependencies:** Document publishing, IBM JCL settlement reconciliation.
