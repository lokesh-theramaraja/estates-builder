# Enterprise integration contract

**Producer:** Visual COBOL (Micro Focus)

**Message identity:** `eventId`, `correlationId`, `aggregateId`, `schemaVersion`.

**Delivery:** at-least-once; consumer must deduplicate by event ID. Publish only after local transaction commit. Use OAuth2 client credentials or platform workload identity; rotate secrets and restrict scopes.

**Failure handling:** transient errors use exponential backoff with jitter and a finite retry budget. Permanent schema/business failures enter a quarantined queue with an owner and replay procedure. Payloads exclude unnecessary PII.

**Known upstream/downstream:** Guidewire claims administration, PL/I intercompany payment clearing.
