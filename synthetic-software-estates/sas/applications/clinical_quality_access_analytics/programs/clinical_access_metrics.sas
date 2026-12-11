options validvarname=any mprint symbolgen;
%let as_of = '14OCT2026'd;
data work.referral_cohort;
  set governed.referral_fact;
  where referral_date <= &as_of and status in ('CLOSED','SCHEDULED');
  if missing(service_line_id) then delete;
  days_to_offer = offer_date - referral_date;
  if days_to_offer < 0 then do;
    putlog "ERROR: Negative referral interval " referral_id=;
    delete;
  end;
run;
proc sql;
  create table work.access_by_service as
  select service_line_id,
         count(*) as referral_count,
         median(days_to_offer) as median_wait,
         sum(case when days_to_offer <= 14 then 1 else 0 end) as within_14_days
  from work.referral_cohort
  group by service_line_id;
quit;
data work.quality_snapshot;
  set work.access_by_service;
  if referral_count < 11 then do;
    median_wait = .;
    within_14_days = .;
    suppression_reason = 'SMALL_CELL';
  end;
  else do;
    access_rate = within_14_days / referral_count;
    suppression_reason = '';
  end;
  snapshot_date = &as_of;
  format snapshot_date yymmdd10. access_rate percent8.1;
run;
proc sort data=work.quality_snapshot;
  by service_line_id;
run;
proc print data=work.quality_snapshot noobs;
  title "Clinical referral access quality snapshot";
run;
