using System;
using System.Configuration;
using System.Globalization;
using Meridian.Benefits.Domain;
using Meridian.Benefits.Persistence;

namespace Meridian.Benefits.Services
{
    public static class BenefitsCaseworkRuntime
    {
        private static readonly object Gate = new object();
        private static BenefitsWorkflowService _service;

        public static BenefitsWorkflowService Service
        {
            get
            {
                if (_service == null)
                    throw new InvalidOperationException("Benefits Casework has not completed application startup.");
                return _service;
            }
        }

        public static void Initialize()
        {
            lock (Gate)
            {
                if (_service != null) return;
                var start = ReadDate("EnrollmentStart");
                var end = ReadDate("EnrollmentEnd");
                var connection = ConfigurationManager.ConnectionStrings["BenefitsCasework"];
                if (connection == null || String.IsNullOrWhiteSpace(connection.ConnectionString))
                    throw new ConfigurationErrorsException("Connection string BenefitsCasework is required.");
                _service = new BenefitsWorkflowService(
                    new BenefitsPolicy(start, end),
                    new SqlBenefitsChangeRequestRepository(connection.ConnectionString));
            }
        }

        private static DateTime ReadDate(string key)
        {
            var configured = ConfigurationManager.AppSettings[key];
            DateTime parsed;
            if (!DateTime.TryParse(configured, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                throw new ConfigurationErrorsException("Application setting " + key + " must contain a valid date.");
            return parsed.Date;
        }
    }
}
