# APP-321 - Mainframe Operations Utilities

## Overview

Validates the presence of a job name before an operations utility proceeds.

## Technology

- IBM mainframe REXX
- Exec script (`.rexx`)

## Capabilities

- Require a job name argument
- Return a nonzero REXX exit code when input is missing
- Report the job being checked

## Structure

- `check_job.rexx`: job-name validation utility

## Configuration

Run through the site's authorized REXX environment and supply a job name. Configure access to scheduler metadata separately.

## Limitations

The sample validates input only; it does not query JES or alter active jobs.
