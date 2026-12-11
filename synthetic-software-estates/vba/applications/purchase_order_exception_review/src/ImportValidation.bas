Option Explicit

Public Function ParseAmount(ByVal rawValue As Variant, ByRef amount As Currency, _
                            ByRef reason As String) As Boolean
    reason = vbNullString
    If IsNull(rawValue) Or IsEmpty(rawValue) Then
        reason = "AMOUNT_REQUIRED"
        Exit Function
    End If
    If Not IsNumeric(rawValue) Then
        reason = "AMOUNT_NOT_NUMERIC"
        Exit Function
    End If
    amount = CCur(rawValue)
    If amount < 0 Then
        reason = "AMOUNT_NEGATIVE"
        Exit Function
    End If
    ParseAmount = True
End Function

Public Function HasRequiredHeaders(ByVal headers As Collection, ByRef missing As String) As Boolean
    Dim expected As Variant
    Dim header As Variant
    Dim found As Boolean
    expected = Array("PO_NUMBER", "INVOICE_NUMBER", "ORDERED_AMOUNT", "INVOICED_AMOUNT")
    missing = vbNullString
    For Each header In expected
        found = False
        Dim actual As Variant
        For Each actual In headers
            If UCase$(Trim$(CStr(actual))) = CStr(header) Then found = True
        Next actual
        If Not found Then missing = missing & CStr(header) & ";"
    Next header
    HasRequiredHeaders = (Len(missing) = 0)
End Function

Public Function NormalizeReference(ByVal sourceValue As String) As String
    NormalizeReference = UCase$(Replace(Trim$(sourceValue), " ", ""))
End Function
