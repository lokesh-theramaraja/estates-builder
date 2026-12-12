Imports System
Imports System.Globalization

Namespace Meridian.Benefits.Legacy
    Public NotInheritable Class BenefitsPlanFormatter
        Private Sub New()
        End Sub

        Public Shared Function FormatWindow(startDate As DateTime, endDate As DateTime) As String
            If endDate.Date < startDate.Date Then
                Throw New ArgumentException("Enrollment window end must not precede its start.")
            End If

            Return String.Format(
                CultureInfo.InvariantCulture,
                "{0:MMM d, yyyy} through {1:MMM d, yyyy}",
                startDate.Date,
                endDate.Date)
        End Function
    End Class
End Namespace
