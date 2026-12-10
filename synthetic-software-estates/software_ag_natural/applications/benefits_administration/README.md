# APP-282 - Benefits Administration

## Overview

Validates a benefits request amount and calls a Natural subprogram for an eligibility result.

## Technology

- Software AG Natural
- Natural subprogram (`.nsp`)
- Natural subprogram call (`.nss`)

## Capabilities

- Reject negative benefit amounts
- Delegate eligibility evaluation to `BNF-ELIGIBILITY`
- Separate request validation from eligibility logic

## Structure

- `benefit.nsp`: request amount validation
- `benefit.nss`: eligibility subprogram invocation

## Configuration

Define the request/result data areas and provide the `BNF-ELIGIBILITY` subprogram in the target Natural library.

## Limitations

No persisted benefit case, policy rules, user authorization, or complete Natural compilation unit is provided.
