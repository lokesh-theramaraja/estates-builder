# Architecture

APP-001 uses a layered monolith. Struts actions handle HTTP and JSON, services enforce account and customer rules, repositories isolate persistence, and domain objects enforce state transitions.

Customer and account aggregates maintain their invariants in domain code. PostgreSQL is authoritative for persistence. The application provides customer lookup to APP-002 for loan eligibility validation.
