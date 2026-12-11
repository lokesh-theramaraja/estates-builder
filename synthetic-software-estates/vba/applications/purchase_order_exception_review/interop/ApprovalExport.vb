Imports System
Imports System.Data

Namespace Northstar.Procurement.Interop
    Public NotInheritable Class ApprovalExport
        Private Sub New()
        End Sub

        Public Shared Function CanApprove(roleName As String, caseOwner As String,
                                          reviewer As String, amount As Decimal) As Boolean
            If String.IsNullOrWhiteSpace(reviewer) OrElse reviewer = caseOwner Then Return False
            If amount < Decimal.Zero Then Return False
            If amount > 25000D AndAlso roleName <> "PROCUREMENT_CONTROLLER" Then Return False
            Return roleName = "PROCUREMENT_REVIEWER" OrElse roleName = "PROCUREMENT_CONTROLLER"
        End Function

        Public Shared Function BuildCaseKey(poNumber As String, invoiceNumber As String) As String
            If String.IsNullOrWhiteSpace(poNumber) OrElse String.IsNullOrWhiteSpace(invoiceNumber) Then
                Throw New ArgumentException("Purchase order and invoice references are required")
            End If
            Return poNumber.Trim().ToUpperInvariant() & ":" & invoiceNumber.Trim().ToUpperInvariant()
        End Function

        Public Shared Function ToExportRow(caseKey As String, decision As String,
                                           actor As String, reasonCode As String,
                                           correlationId As Guid) As DataRow
            If String.IsNullOrWhiteSpace(caseKey) OrElse String.IsNullOrWhiteSpace(actor) Then
                Throw New ArgumentException("Case and actor identifiers are required")
            End If
            If decision <> "APPROVED" AndAlso decision <> "HELD" AndAlso decision <> "REJECTED" Then
                Throw New ArgumentOutOfRangeException(NameOf(decision))
            End If
            Dim table As New DataTable("VarianceDecision")
            table.Columns.Add("CaseKey", GetType(String))
            table.Columns.Add("Decision", GetType(String))
            table.Columns.Add("Actor", GetType(String))
            table.Columns.Add("ReasonCode", GetType(String))
            table.Columns.Add("CorrelationId", GetType(Guid))
            Dim row = table.NewRow()
            row("CaseKey") = caseKey
            row("Decision") = decision
            row("Actor") = actor
            row("ReasonCode") = If(reasonCode, String.Empty)
            row("CorrelationId") = correlationId
            Return row
        End Function
    End Class
End Namespace
