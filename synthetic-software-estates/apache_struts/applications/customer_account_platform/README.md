# APP-001 - Customer Account Platform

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
- `database`: PostgreSQL schema and fictional seed data
- `src/test/java`: domain test examples
- `deployment`: application-server deployment notes

## Configuration

Use `java:comp/env/jdbc/MeridianAccounts` for PostgreSQL. Configure Struts only through the application server's deployed WAR. No credentials are stored in source control.

## Limitations

The repository demonstrates persistence boundaries and domain logic with an in-memory repository in the HTTP action. The PostgreSQL JDBC implementation is not a claim of complete runtime database integration.
