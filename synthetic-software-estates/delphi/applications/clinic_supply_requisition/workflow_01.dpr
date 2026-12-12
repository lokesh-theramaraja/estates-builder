program clinic_supply_requisition;
uses SysUtils, WorkflowPolicy;
begin
  if ParamCount < 1 then Halt(2);
  if not CanSubmit(ParamStr(1), 1) then Halt(3);
  WriteLn('Clinic Supply Requisition: request queued for review');
end.
