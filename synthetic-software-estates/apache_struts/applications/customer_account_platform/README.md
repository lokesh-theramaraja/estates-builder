# APP-001 - Customer Account Platform

## About Repo

- **Description:** Owns customer onboarding and deposit account lifecycle operations for Meridian Retail Banking.
- **Lines of code:** 272 production source LOC (nonblank, non-comment Java, JSP, and JSPX lines; tests excluded).
- **Repo size:** 20.60 KiB (21,093 bytes; application directory footprint).
- **File types:** `.java`, `.jsp`, `.jspx`, `.md`, `.properties`, `.sql`, `.tld`, `.xml`, `.yaml`.
- **PII/PCI/other sensitive data:** Customer names, contact details, account identifiers, balances, and onboarding status are sensitive PII and financial data. No live customer or cardholder records are included.

## Overview

Owns customer onboarding and deposit account lifecycle operations for Meridian Retail Banking.

## Technology

- Java 11
- Apache Struts 2
- JSP/JSPX registration UI and JSON action responses
- Meridian Struts text-field tag library
- Resource-bundle labels and messages
- PostgreSQL
- Maven WAR packaging
- Legacy application-server deployment

## Capabilities

- Customer registration and activation
- Browser-based customer registration through `/customers/register-page.action`
- Checking and savings account opening
- Credit, debit, and balance validation
- Account closure with zero-balance enforcement
- Customer lookup integration for lending

## Structure

- `src/main/java`: actions, services, repositories, and domain objects
- `src/main/resources`: Struts configuration
- `src/main/webapp/WEB-INF/views`: customer registration page and JSPX result region
- `src/main/webapp/WEB-INF/tld`: reusable Struts text-field tag
- `src/main/webapp/WEB-INF`: web deployment descriptor and tag-library mapping
- `database`: PostgreSQL schema and seed data
- `src/test/java`: domain unit tests
- `deployment`: application-server deployment notes

## Configuration

Use `java:comp/env/jdbc/MeridianAccounts` for PostgreSQL. Configure Struts only through the application server's deployed WAR. No credentials are stored in source control.
