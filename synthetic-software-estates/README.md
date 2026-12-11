# Synthetic Software Estates

This repository contains fictional, interconnected software estates for experimenting with software architecture, code analysis, integrations, and quality engineering. The applications span legacy mainframe platforms, enterprise Java, IBM i, desktop databases, telecom systems, and healthcare.

All organisations, records, identifiers, and sample data are fictional. Source artefacts are representative examples rather than claims of production readiness. Native vendor tooling is required for some formats and platforms; compilation or execution is only reported where explicitly verified.

## Estates

| Estate | Applications | Domain | Folder |
|---|---:|---|---|
| Aurelia Financial Group | 6 | Banking ecosystem | [`aurelia_financial_group/`](./aurelia_financial_group/) |
| Apache Struts | 2 | Banking | [`apache_struts/`](./apache_struts/) |
| IBM i RPG | 6 | AS/400 manufacturing | [`ibm_i_rpg/`](./ibm_i_rpg/) |
| Microsoft Access | 2 | Small-business departmental databases | [`microsoft_access/`](./microsoft_access/) |
| Broadcom AutoSys | 2 | Banking batch scheduling | [`broadcom_autosys/`](./broadcom_autosys/) |
| C | 2 | Telecom systems and protocol handling | [`c/`](./c/) |
| IBM CICS | 2 | Banking transactions and fraud controls | [`ibm_cics/`](./ibm_cics/) |
| IBM Db2 | 2 | Banking ledger and customer data | [`ibm_db2/`](./ibm_db2/) |
| IBM FOCUS | 1 | Mainframe reporting and BI | [`ibm_focus/`](./ibm_focus/) |
| IBM IMS | 2 | Airline reservations and loyalty | [`ibm_ims/`](./ibm_ims/) |
| IBM JCL | 2 | Mainframe batch processing | [`ibm_jcl/`](./ibm_jcl/) |
| JavaServer Faces | 2 | Enterprise case and policy management | [`java_server_faces/`](./java_server_faces/) |
| Software AG Natural | 2 | Government records and benefits | [`software_ag_natural/`](./software_ag_natural/) |
| Perl | 2 | Telecom inventory and provisioning | [`perl/`](./perl/) |
| IBM PL/I | 2 | Banking transactions and risk | [`ibm_pli/`](./ibm_pli/) |
| SAP PowerBuilder | 2 | Healthcare registration and scheduling | [`sap_powerbuilder/`](./sap_powerbuilder/) |
| IBM REXX | 2 | Mainframe operations and audit | [`ibm_rexx/`](./ibm_rexx/) |

The additional technology estate folder list and application counts are also available in [`ADDITIONAL-ESTATES-INDEX.md`](./ADDITIONAL-ESTATES-INDEX.md).

## Repository Layout

- Each platform has a snake_case folder with a platform README and an `applications/` directory. Application folders are named for their business capability, not internal tracking IDs.
- Application directories contain their own README describing purpose, technologies, capabilities, structure, configuration, and known limitations.
- Platform READMEs hold organization or domain context, application registries, shared models, and integration details.
- The Apache Struts and IBM i platform READMEs also include shared domain models, application relationships, and architecture context.
- Other technology estates use representative native-format artifacts such as `.jil`, `.c`, `.bms`, `.ddl`, `.fex`, `.dbd`, `.xhtml`, `.nat`, `.pl`, `.pli`, `.srd`, `.rexx`, and `.jcl`.

## Verification Notes

The Meridian Java applications include Maven test suites that have been run successfully. Other estate formats depend on platform-specific compilers, runtimes, or vendor tools and have not been treated as verified builds unless stated in their quality notes. Files with proprietary binary formats are documented as descriptors or representative artefacts where a native binary database could not be generated here.
