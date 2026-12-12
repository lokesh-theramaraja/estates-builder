using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Meridian.Benefits.Domain
{
    public sealed class BenefitsPolicy
    {
        private static readonly HashSet<string> EligiblePlans =
            new HashSet<string>(StringComparer.Ordinal)
            {
                "MEDICAL_STANDARD",
                "MEDICAL_PLUS",
                "DENTAL_BASIC",
                "VISION"
            };

        private readonly DateTime _windowStart;
        private readonly DateTime _windowEnd;

        public BenefitsPolicy(DateTime windowStart, DateTime windowEnd)
        {
            _windowStart = windowStart.Date;
            _windowEnd = windowEnd.Date;
            if (_windowEnd < _windowStart)
                throw new ArgumentException("Enrollment window end must not precede its start.");
        }

        public DateTime WindowStart { get { return _windowStart; } }
        public DateTime WindowEnd { get { return _windowEnd; } }

        public EligibilityResult Evaluate(string employeeId, string planCode, DateTime effectiveDate)
        {
            var result = new EligibilityResult
            {
                PlanCode = planCode ?? String.Empty,
                EffectiveDate = effectiveDate.Date,
                Eligible = false
            };

            if (String.IsNullOrWhiteSpace(employeeId) ||
                !Regex.IsMatch(employeeId.Trim(), @"^[A-Z0-9-]{4,24}$"))
            {
                result.Code = "EMPLOYEE_ID_INVALID";
                return result;
            }

            if (String.IsNullOrWhiteSpace(planCode) || !EligiblePlans.Contains(planCode.Trim()))
            {
                result.Code = "PLAN_NOT_ELIGIBLE";
                return result;
            }

            if (effectiveDate.Date < _windowStart || effectiveDate.Date > _windowEnd)
            {
                result.Code = "EFFECTIVE_DATE_OUTSIDE_ENROLLMENT";
                return result;
            }

            result.Eligible = true;
            result.Code = "ELIGIBLE_FOR_REVIEW";
            return result;
        }
    }
}
