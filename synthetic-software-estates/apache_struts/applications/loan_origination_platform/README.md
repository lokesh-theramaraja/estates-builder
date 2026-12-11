# APP-002 - Loan Origination Platform

## About Repo

- **Description:** Owns loan application intake, validation, review routing, and lending decisions for Meridian Commercial Lending.
- **Lines of code:** 201 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 15.86 KiB (16,236 bytes; application directory footprint).
- **File types:** `.java`, `.md`, `.sql`, `.xml`, `.yaml`.
- **PII/PCI/other sensitive data:** Customer identifiers, loan requests, employment and income details, and credit decisions are sensitive PII and financial data. No live customer or cardholder records are included.

## Overview

Owns loan application intake, validation, review routing, and lending decisions for Meridian Commercial Lending.

## Technology

- Java 11
- Apache Struts 2
- JSP and JSON
- PostgreSQL
- Maven WAR packaging
- Legacy application-server deployment

## Capabilities

- Loan application creation and submission
- Customer existence validation through APP-001
- Amount and term validation
- State-controlled underwriting decisions
- Required decline reasons
- Timeout and failure handling for the customer integration

## Structure

- `src/main/java`: actions, services, repositories, domain objects, and integration client
- `src/main/resources`: Struts configuration
- `src/main/webapp`: legacy web deployment descriptors
- `database`: PostgreSQL schema and seed data
- `src/test/java`: domain and state-transition tests
- `deployment`: application-server deployment notes

## Configuration

Set the `meridian.customer.base-url` JVM property to the deployed Customer Account Platform URL. Configure `java:comp/env/jdbc/MeridianLoans` for PostgreSQL.
