using System;
using Meridian.Benefits.Domain;
using Meridian.Benefits.Persistence;

namespace Meridian.Benefits.Services
{
    public sealed class BenefitsWorkflowService
    {
        private readonly BenefitsPolicy _policy;
        private readonly IBenefitsChangeRequestRepository _requests;

        public BenefitsWorkflowService(
            BenefitsPolicy policy,
            IBenefitsChangeRequestRepository requests)
        {
            if (policy == null) throw new ArgumentNullException("policy");
            if (requests == null) throw new ArgumentNullException("requests");
            _policy = policy;
            _requests = requests;
        }

        public EligibilityResult Preview(string employeeId, string planCode, DateTime effectiveDate)
        {
            return _policy.Evaluate(employeeId, planCode, effectiveDate);
        }

        public BenefitsChangeRequest Submit(
            string reference,
            string employeeId,
            string planCode,
            DateTime effectiveDate,
            string correlationId)
        {
            if (String.IsNullOrWhiteSpace(reference) || reference.Length > 40)
                throw new ArgumentException("A request reference of at most 40 characters is required.", "reference");
            if (String.IsNullOrWhiteSpace(correlationId) || correlationId.Length > 80)
                throw new ArgumentException("A correlation identifier of at most 80 characters is required.", "correlationId");

            var eligibility = _policy.Evaluate(employeeId, planCode, effectiveDate);
            if (!eligibility.Eligible) throw new BenefitsPolicyException(eligibility.Code);

            var request = new BenefitsChangeRequest
            {
                Reference = reference.Trim(),
                EmployeeId = employeeId.Trim(),
                PlanCode = planCode.Trim(),
                EffectiveDate = effectiveDate.Date,
                CorrelationId = correlationId.Trim(),
                Status = "PENDING_REVIEW",
                Version = 1,
                SubmittedAtUtc = DateTime.UtcNow
            };
            return _requests.GetOrCreate(request);
        }

        public BenefitsChangeRequest Find(string reference)
        {
            if (String.IsNullOrWhiteSpace(reference)) return null;
            return _requests.Find(reference.Trim());
        }
    }
}
