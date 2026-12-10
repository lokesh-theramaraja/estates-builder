**FREE
ctl-opt main(Main) option(*srcstmt:*nodebugio);
dcl-proc Main;
  dcl-pi *n;
  end-pi;
  dcl-s itemId char(20);
  dcl-s transactionQty packed(11:3);
  dcl-s availableQty packed(11:3);
  dcl-s lotStatus char(10);

  itemId = 'BRG-100';
  transactionQty = 12;
  availableQty = 100;
  lotStatus = 'AVAILABLE';

  if lotStatus <> 'AVAILABLE';
    dsply 'Lot is unavailable';
    return;
  endif;
  if transactionQty > availableQty;
    dsply 'Insufficient inventory';
    return;
  endif;
  availableQty -= transactionQty;
  dsply ('Balance=' + %char(availableQty));
end-proc;
