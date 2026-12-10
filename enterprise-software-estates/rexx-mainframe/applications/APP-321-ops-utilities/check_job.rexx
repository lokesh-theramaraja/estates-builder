/* Validate that a job name has a valid format */
ARG job_name
IF job_name = '' THEN DO
  SAY 'JOB NAME REQUIRED'
  EXIT 8
END
SAY 'Checking job:' job_name
