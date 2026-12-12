#r "bin/BenefitsCasework.Web.dll"
using System;
using Meridian.Benefits.Domain;

var policy = new BenefitsPolicy(
    new DateTime(2026, 11, 1),
    new DateTime(2027, 1, 31));
var review = policy.Evaluate(
    "EMP-104205",
    "MEDICAL_PLUS",
    new DateTime(2027, 1, 1));

if (!review.Eligible)
{
    throw new InvalidOperationException(review.Code);
}

Console.WriteLine("Benefit plan is eligible for HR review.");
