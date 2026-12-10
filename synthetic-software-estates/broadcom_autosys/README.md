# Meridian End-of-Day Batch Estate

Autosys JIL estate for regulated banking batch scheduling. It coordinates ledger close, reconciliation, data feeds, dependencies, and failure recovery.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-211 | End-of-Day Close | Banking operations | AutoSys JIL |
| APP-212 | Account Reconciliation | Banking controls | AutoSys JIL |

## Platform Notes

Account reconciliation depends on successful completion of the end-of-day close. Import the JIL only after setting approved job owners, calendars, and environment-specific command and log paths.
