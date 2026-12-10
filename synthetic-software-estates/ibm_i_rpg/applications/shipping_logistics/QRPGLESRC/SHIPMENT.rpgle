**FREE
ctl-opt main(Main) option(*srcstmt:*nodebugio);
dcl-proc Main;
  dcl-pi *n;
  end-pi;
  dcl-s shipmentId char(12);
  dcl-s lotStatus char(10);
  dcl-s quantity packed(9:2);
  dcl-s available packed(9:2);

  shipmentId = 'SHP-260001';
  lotStatus = 'AVAILABLE';
  quantity = 50;
  available = 75;

  if lotStatus <> 'AVAILABLE';
    dsply 'Shipment blocked: lot hold';
    return;
  endif;
  if quantity > available;
    dsply 'Shipment quantity exceeds available';
    return;
  endif;
  dsply ('Shipment ' + shipmentId + ' validated');
end-proc;
