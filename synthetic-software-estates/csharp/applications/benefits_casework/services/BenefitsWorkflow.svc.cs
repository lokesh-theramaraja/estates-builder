using System;
using System.ServiceModel;
using Meridian.Benefits.Domain;
using Meridian.Benefits.Services;

namespace Meridian.Benefits
{
    [ServiceContract(Namespace = "urn:aurelia:benefits:v1")]
    public interface IBenefitsWorkflowService
    {
        [OperationContract]
        EligibilityResult PreviewEligibility(string employeeId, string planCode, DateTime effectiveDate);

        [OperationContract]
        BenefitsChangeRequest GetRequestStatus(string reference);
    }

    [ServiceBehavior(IncludeExceptionDetailInFaults = false)]
    public sealed class BenefitsWorkflowServiceHost : IBenefitsWorkflowService
    {
        public EligibilityResult PreviewEligibility(string employeeId, string planCode, DateTime effectiveDate)
        {
            return BenefitsCaseworkRuntime.Service.Preview(employeeId, planCode, effectiveDate);
        }

        public BenefitsChangeRequest GetRequestStatus(string reference)
        {
            return BenefitsCaseworkRuntime.Service.Find(reference);
        }
    }
}
