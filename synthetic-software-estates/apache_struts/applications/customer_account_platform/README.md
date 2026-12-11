# APP-001 - Customer Account Platform

## About Repo

- **Description:** Owns customer onboarding and deposit account lifecycle operations for Meridian Retail Banking.
- **Lines of code:** 254 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 16.74 KiB (17,138 bytes; application directory footprint).
- **File types:** `.java`, `.md`, `.sql`, `.xml`, `.yaml`.
- **PII/PCI/other sensitive data:** Customer names, contact details, account identifiers, balances, and onboarding status are sensitive PII and financial data. No live customer or cardholder records are included.

## Overview

Owns customer onboarding and deposit account lifecycle operations for Meridian Retail Banking.

## Technology

- Java 11
- Apache Struts 2
- JSP and JSON
- PostgreSQL
- Maven WAR packaging
- Legacy application-server deployment

## Capabilities

- Customer registration and activation
- Checking and savings account opening
- Credit, debit, and balance validation
- Account closure with zero-balance enforcement
- Customer lookup integration for lending

## Structure

- `src/main/java`: actions, services, repositories, and domain objects
- `src/main/resources`: Struts configuration
- `src/main/webapp`: legacy web deployment descriptors
- `database`: PostgreSQL schema and seed data
- `src/test/java`: domain unit tests
- `deployment`: application-server deployment notes

## Configuration

Use `java:comp/env/jdbc/MeridianAccounts` for PostgreSQL. Configure Struts only through the application server's deployed WAR. No credentials are stored in source control.
