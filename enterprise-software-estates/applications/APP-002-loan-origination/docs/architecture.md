# Architecture

APP-002 is a workflow-oriented layered monolith. Struts actions expose loan operations, the application service coordinates state transitions and customer verification, and repositories isolate persistence.

The customer lookup client calls APP-001 over REST with bounded timeouts. Unavailable or unknown customers prevent application creation. Loan decisions require the application to reach `UNDER_REVIEW` first.
