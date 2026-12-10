**FREE
ctl-opt main(Main) option(*srcstmt:*nodebugio);
dcl-proc Main;
  dcl-pi *n;
  end-pi;
  dcl-s lotId char(20);
  dcl-s disposition char(10);
  dcl-s defectCount packed(5);

  lotId = 'LOT-260101';
  defectCount = 0;
  if defectCount = 0;
    disposition = 'ACCEPTED';
  else;
    disposition = 'REJECTED';
  endif;
  dsply ('Lot=' + lotId + ' disposition=' + disposition);
end-proc;
