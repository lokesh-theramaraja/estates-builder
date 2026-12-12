using System;
using System.Runtime.Serialization;

namespace Meridian.Benefits.Domain
{
    [DataContract]
    public sealed class BenefitsChangeRequest
    {
        [DataMember(Order = 1)] public string Reference { get; set; }
        [DataMember(Order = 2)] public string EmployeeId { get; set; }
        [DataMember(Order = 3)] public string PlanCode { get; set; }
        [DataMember(Order = 4)] public DateTime EffectiveDate { get; set; }
        [DataMember(Order = 5)] public string CorrelationId { get; set; }
        [DataMember(Order = 6)] public string Status { get; set; }
        [DataMember(Order = 7)] public int Version { get; set; }
        [DataMember(Order = 8)] public DateTime SubmittedAtUtc { get; set; }
    }

    [DataContract]
    public sealed class EligibilityResult
    {
        [DataMember(Order = 1)] public bool Eligible { get; set; }
        [DataMember(Order = 2)] public string Code { get; set; }
        [DataMember(Order = 3)] public string PlanCode { get; set; }
        [DataMember(Order = 4)] public DateTime EffectiveDate { get; set; }
    }

    public sealed class BenefitsPolicyException : Exception
    {
        public BenefitsPolicyException(string code) : base(code)
        {
            Code = code;
        }

        public string Code { get; private set; }
    }

    public sealed class BenefitsRequestConflictException : Exception
    {
        public BenefitsRequestConflictException(string message) : base(message) { }
    }
}
