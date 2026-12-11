**free
ctl-opt dftactgrp(*no) option(*srcstmt:*nounref);
dcl-proc GetAvailableQuantity export;
  dcl-pi *n ind;
    itemId char(15) const;
    facility char(10) const;
    available packed(11:2);
  end-pi;
  exec sql
    select coalesce(sum(ON_HAND_QTY - RESERVED_QTY), 0)
      into :available
      from ITEM_LOT
     where ITEM_ID = :itemId
       and FACILITY_ID = :facility
       and QUALITY_STATUS = 'RELEASED';
  if sqlcode < 0;
    return *off;
  endif;
  return *on;
end-proc;
dcl-proc ReserveComponents export;
  dcl-pi *n packed(9:2);
    workOrderId char(12) const;
    itemId char(15) const;
    facility char(10) const;
    quantity packed(9:2) const;
  end-pi;
  exec sql
    update ITEM_LOT
       set RESERVED_QTY = RESERVED_QTY + :quantity
     where ITEM_ID = :itemId
       and FACILITY_ID = :facility
       and QUALITY_STATUS = 'RELEASED'
       and ON_HAND_QTY - RESERVED_QTY >= :quantity;
  if sqlcode = 0 and sqlerrd(3) > 0;
    exec sql
      insert into WORK_ORDER_RESERVATION
        (WORK_ORDER_ID, ITEM_ID, FACILITY_ID, RESERVED_QTY, CREATED_AT)
      values (:workOrderId, :itemId, :facility, :quantity, current_timestamp);
    if sqlcode = 0;
      return quantity;
    endif;
  endif;
  return 0;
end-proc;
