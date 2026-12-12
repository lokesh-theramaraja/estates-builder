/* Export only acknowledged jobs from the current operations queue. */
parse arg queueFile outputFile
if queueFile = '' | outputFile = '' then do
  say 'Usage: EXPORT_ACCEPTED_JOBS queue-file output-file'
  exit 2
end
in. = ''
in.0 = 0
address TSO "EXECIO * DISKR" queueFile "(STEM IN. FINIS"
if rc <> 0 then exit 8
out. = ''
out.0 = 0
do i = 1 to in.0
  parse var in.i jobName status remaining
  if jobName <> '' & status = 'ACK' then do
    out.0 = out.0 + 1
    out.out.0 = jobName || '|' || status
  end
end
address TSO "EXECIO" out.0 "DISKW" outputFile "(STEM OUT. FINIS"
if rc <> 0 then exit 12
say out.0 'acknowledged jobs exported'
exit 0
