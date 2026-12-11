# Deployment and operations

- Schedule the JCL stream after inbound file arrival; verify dataset generation, record counts, and control totals before matching.
- Use the batch checkpoint and run identifier for restart; archive input, match, exception, and control reports under the accounting period.
- Stop downstream settlement when control totals differ or the prior run is incomplete; reconcile posted and held counts before restart.
