Imports System
Imports System.Configuration
Imports System.Globalization
Imports System.Web.UI

Namespace Meridian.Benefits.Legacy
    Partial Public Class BenefitsSummaryPage
        Inherits Page

        Protected EnrollmentWindow As Global.System.Web.UI.WebControls.Label

        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            Dim startDate = DateTime.Parse(
                ConfigurationManager.AppSettings("EnrollmentStart"),
                CultureInfo.InvariantCulture)
            Dim endDate = DateTime.Parse(
                ConfigurationManager.AppSettings("EnrollmentEnd"),
                CultureInfo.InvariantCulture)
            EnrollmentWindow.Text = BenefitsPlanFormatter.FormatWindow(startDate, endDate)
        End Sub
    End Class
End Namespace
