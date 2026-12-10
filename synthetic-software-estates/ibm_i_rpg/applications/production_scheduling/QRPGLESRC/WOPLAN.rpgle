**FREE
ctl-opt main(Main) option(*srcstmt:*nodebugio);
dcl-proc Main;
  dcl-pi *n;
  end-pi;
  dcl-s workOrder char(12);
  dcl-s status char(10);
  dcl-s plannedQty packed(9:2);

  workOrder = 'WO-260001';
  status = 'PLANNED';
  plannedQty = 500;
  if plannedQty <= 0;
    dsply 'Quantity must be positive';
    return;
  endif;
  dsply ('Work order ' + workOrder + ' status ' + status);
end-proc;
