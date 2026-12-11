Option Explicit

Public Function ValidateVariance(ByVal ordered As Currency, ByVal invoiced As Currency, _
                                 ByVal tolerance As Currency, ByRef reason As String) As Boolean
    reason = vbNullString
    If ordered < 0 Or invoiced < 0 Or tolerance < 0 Then
        reason = "NEGATIVE_AMOUNT"
        Exit Function
    End If
    If ordered = 0 And invoiced <> 0 Then
        reason = "INVOICE_WITHOUT_ORDER"
        Exit Function
    End If
    If Abs(ordered - invoiced) > tolerance Then
        reason = "TOLERANCE_EXCEEDED"
        Exit Function
    End If
    ValidateVariance = True
End Function

Public Function CanApprove(ByVal roleName As String, ByVal caseOwner As String, _
                           ByVal reviewer As String, ByVal amount As Currency) As Boolean
    If Len(Trim$(reviewer)) = 0 Or reviewer = caseOwner Then Exit Function
    If amount > 25000 And roleName <> "PROCUREMENT_CONTROLLER" Then Exit Function
    If roleName <> "PROCUREMENT_REVIEWER" And roleName <> "PROCUREMENT_CONTROLLER" Then Exit Function
    CanApprove = True
End Function

Public Function BuildCaseKey(ByVal purchaseOrderId As String, ByVal invoiceId As String) As String
    If Len(Trim$(purchaseOrderId)) = 0 Or Len(Trim$(invoiceId)) = 0 Then
        Err.Raise vbObjectError + 410, "ReviewWorkflow", "Purchase order and invoice are required"
    End If
    BuildCaseKey = UCase$(purchaseOrderId) & ":" & UCase$(invoiceId)
End Function
