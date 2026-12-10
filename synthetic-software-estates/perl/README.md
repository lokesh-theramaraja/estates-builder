# RelayPerl Telecom Estate

Perl scripting estate for device inventory and service provisioning. Includes modules, validation, retry, and audit output.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-291 | Device Inventory | Telecom operations | Perl |
| APP-292 | Service Provisioning | Telecom provisioning | Perl |

## Platform Notes

Device Inventory validates serial identifiers before import; Service Provisioning checks required service and device identifiers. Production deployment needs approved network adapters, durable auditing, and retry handling.
