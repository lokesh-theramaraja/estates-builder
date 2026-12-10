# APP-002 - Loan Origination Platform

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
- `database`: PostgreSQL schema and fictional seed data
- `src/test/java`: domain and state-transition examples
- `deployment`: application-server deployment notes

## Configuration

Set the `meridian.customer.base-url` JVM property to the deployed Customer Account Platform URL. Configure `java:comp/env/jdbc/MeridianLoans` for PostgreSQL.

## Limitations

The HTTP client demonstrates integration failure handling, and repositories demonstrate persistence boundaries. A production JDBC adapter and asynchronous underwriter workflow are outside the generated scope.
