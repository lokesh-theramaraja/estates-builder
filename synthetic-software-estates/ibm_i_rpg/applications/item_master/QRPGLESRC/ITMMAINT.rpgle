**FREE
ctl-opt main(Main) option(*srcstmt:*nodebugio);
dcl-proc Main;
  dcl-pi *n;
  end-pi;

  dcl-s itemId char(20);
  dcl-s itemDescription varchar(100);
  dcl-s status char(10);

  itemId = 'BRG-100';
  itemDescription = 'Precision bearing assembly';
  status = 'ACTIVE';

  dsply ('Item ' + itemId + ' status ' + status);
  return;
end-proc;
