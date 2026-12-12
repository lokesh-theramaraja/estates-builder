unit WorkflowPolicy;
interface
function CanSubmit(const Reference: string; Quantity: Integer): Boolean;
implementation
function CanSubmit(const Reference: string; Quantity: Integer): Boolean;
begin
  Result := (Trim(Reference) <> '') and (Quantity > 0);
end;
end.
