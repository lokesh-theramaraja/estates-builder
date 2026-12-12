using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Meridian.Benefits.Domain;
using Meridian.Benefits.Services;

namespace Meridian.Benefits
{
    public partial class BenefitsRequestPage : Page
    {
        protected void SubmitRequest_Click(object sender, EventArgs e)
        {
            DateTime effectiveDate;
            if (!DateTime.TryParseExact(
                    EffectiveDateInput.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out effectiveDate))
            {
                ShowMessage("Choose a valid effective date.");
                return;
            }

            var correlationId = Context.Items["CorrelationId"] as string ?? Guid.NewGuid().ToString("N");
            var reference = "BEN-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
            try
            {
                var request = BenefitsCaseworkRuntime.Service.Submit(
                    reference,
                    EmployeeIdInput.Text,
                    PlanSelector.SelectedPlanCode,
                    effectiveDate,
                    correlationId);
                ShowMessage("Request " + request.Reference + " is " + request.Status + ".");
            }
            catch (BenefitsPolicyException exception)
            {
                ShowMessage(exception.Code);
            }
            catch (BenefitsRequestConflictException)
            {
                ShowMessage("A request with this reference already exists.");
            }
        }

        private void ShowMessage(string message)
        {
            DecisionMessage.Text = HttpUtility.HtmlEncode(message);
        }
    }
}
