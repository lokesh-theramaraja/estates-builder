%dw 2.0
output application/json
---
{
  reference: payload.reference,
  status: upper(payload.status default "REVIEW"),
  correlationId: attributes.headers.'x-correlation-id' default "unassigned",
  decision: if (isEmpty(payload.reference default "")) "QUARANTINE" else "NORMALIZED"
}
