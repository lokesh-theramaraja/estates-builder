# APP-002 - Loan Origination Platform

## About Repo

- **Description:** Owns loan application intake, validation, review routing, and lending decisions for Meridian Commercial Lending.
- **Lines of code:** 226 production source LOC (nonblank, non-comment Java, JSP, and JSPX lines; tests excluded).
- **Repo size:** 19.78 KiB (20,254 bytes; application directory footprint).
- **File types:** `.java`, `.jsp`, `.jspx`, `.md`, `.properties`, `.sql`, `.tld`, `.xml`, `.yaml`.
- **PII/PCI/other sensitive data:** Customer identifiers, loan requests, employment and income details, and credit decisions are sensitive PII and financial data. No live customer or cardholder records are included.

## Overview

Owns loan application intake, validation, review routing, and lending decisions for Meridian Commercial Lending.

## Technology

- Java 11
- Apache Struts 2
- JSP/JSPX loan-intake UI and JSON action responses
- Meridian Struts text-field tag library
- Resource-bundle labels and messages
- PostgreSQL
- Maven WAR packaging
- Legacy application-server deployment

## Capabilities

- Loan application creation and submission
- Browser-based loan intake through `/loans/apply-page.action`
- Customer existence validation through APP-001
- Amount and term validation
- State-controlled underwriting decisions
- Required decline reasons
- Timeout and failure handling for the customer integration

## Structure

- `src/main/java`: actions, services, repositories, domain objects, and integration client
- `src/main/resources`: Struts configuration
- `src/main/webapp/WEB-INF/views`: loan intake page and JSPX result region
- `src/main/webapp/WEB-INF/tld`: reusable Struts text-field tag
- `src/main/webapp/WEB-INF`: web deployment descriptor and tag-library mapping
- `database`: PostgreSQL schema and seed data
- `src/test/java`: domain and state-transition tests
- `deployment`: application-server deployment notes

## Configuration

Set the `meridian.customer.base-url` JVM property to the deployed Customer Account Platform URL. Configure `java:comp/env/jdbc/MeridianLoans` for PostgreSQL.
