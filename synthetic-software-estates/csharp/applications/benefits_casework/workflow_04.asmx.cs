using System;
using System.Web.Services;
using Meridian.Benefits.Domain;
using Meridian.Benefits.Services;

namespace Meridian.Benefits
{
    [WebService(Namespace = "urn:aurelia:benefits:v1")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public sealed class BenefitsAdministrationService : WebService
    {
        [WebMethod(Description = "Checks plan eligibility and the open-enrollment effective-date window.")]
        public EligibilityResult PreviewEligibility(string employeeId, string planCode, DateTime effectiveDate)
        {
            return BenefitsCaseworkRuntime.Service.Preview(employeeId, planCode, effectiveDate);
        }

        [WebMethod(Description = "Returns a request's current review state by non-sensitive reference.")]
        public BenefitsChangeRequest GetRequestStatus(string reference)
        {
            return BenefitsCaseworkRuntime.Service.Find(reference);
        }
    }
}
