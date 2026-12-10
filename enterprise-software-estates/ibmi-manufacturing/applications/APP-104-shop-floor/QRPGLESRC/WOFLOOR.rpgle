**FREE
ctl-opt main(Main) option(*srcstmt:*nodebugio);
dcl-proc Main;
  dcl-pi *n;
  end-pi;
  dcl-s workOrder char(12);
  dcl-s goodQty packed(9:2);
  dcl-s scrapQty packed(9:2);
  dcl-s status char(10);

  workOrder = 'WO-260001';
  goodQty = 100;
  scrapQty = 2;
  status = 'IN_PROCESS';

  if goodQty < 0 or scrapQty < 0;
    dsply 'Quantity cannot be negative';
    return;
  endif;
  dsply ('WO=' + workOrder + ' status=' + status);
end-proc;
