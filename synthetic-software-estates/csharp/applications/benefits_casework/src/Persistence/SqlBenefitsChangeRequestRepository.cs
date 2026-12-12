using System;
using System.Data;
using System.Data.SqlClient;
using Meridian.Benefits.Domain;

namespace Meridian.Benefits.Persistence
{
    public sealed class SqlBenefitsChangeRequestRepository : IBenefitsChangeRequestRepository
    {
        private readonly string _connectionString;

        public SqlBenefitsChangeRequestRepository(string connectionString)
        {
            if (String.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("A SQL Server connection string is required.", "connectionString");
            _connectionString = connectionString;
        }

        public BenefitsChangeRequest Find(string reference)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"SELECT Reference, EmployeeId, PlanCode, EffectiveDate, CorrelationId,
                         Status, Version, SubmittedAtUtc
                  FROM dbo.BenefitChangeRequest WHERE Reference = @Reference;", connection))
            {
                command.Parameters.Add("@Reference", SqlDbType.VarChar, 40).Value = reference;
                connection.Open();
                using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                    return reader.Read() ? ReadRequest(reader) : null;
            }
        }

        public BenefitsChangeRequest GetOrCreate(BenefitsChangeRequest request)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    BenefitsChangeRequest existing;
                    using (var lookup = new SqlCommand(
                        @"SELECT Reference, EmployeeId, PlanCode, EffectiveDate, CorrelationId,
                                 Status, Version, SubmittedAtUtc
                          FROM dbo.BenefitChangeRequest WITH (UPDLOCK, HOLDLOCK)
                          WHERE Reference = @Reference;",
                        connection, transaction))
                    {
                        lookup.Parameters.Add("@Reference", SqlDbType.VarChar, 40).Value = request.Reference;
                        using (var reader = lookup.ExecuteReader(CommandBehavior.SingleRow))
                            existing = reader.Read() ? ReadRequest(reader) : null;
                    }

                    if (existing != null)
                    {
                        transaction.Commit();
                        if (!SameRequest(existing, request))
                            throw new BenefitsRequestConflictException(
                                "Request reference was reused with different benefit details.");
                        return existing;
                    }

                    InsertRequest(connection, transaction, request);
                    InsertAudit(connection, transaction, request);
                    transaction.Commit();
                    return request;
                }
            }
        }

        private static void InsertRequest(
            SqlConnection connection,
            SqlTransaction transaction,
            BenefitsChangeRequest request)
        {
            using (var command = new SqlCommand(
                @"INSERT INTO dbo.BenefitChangeRequest
                    (Reference, EmployeeId, PlanCode, EffectiveDate, CorrelationId, Status, Version, SubmittedAtUtc)
                  VALUES
                    (@Reference, @EmployeeId, @PlanCode, @EffectiveDate, @CorrelationId, @Status, @Version, @SubmittedAtUtc);",
                connection, transaction))
            {
                command.Parameters.Add("@Reference", SqlDbType.VarChar, 40).Value = request.Reference;
                command.Parameters.Add("@EmployeeId", SqlDbType.VarChar, 24).Value = request.EmployeeId;
                command.Parameters.Add("@PlanCode", SqlDbType.VarChar, 32).Value = request.PlanCode;
                command.Parameters.Add("@EffectiveDate", SqlDbType.Date).Value = request.EffectiveDate.Date;
                command.Parameters.Add("@CorrelationId", SqlDbType.VarChar, 80).Value = request.CorrelationId;
                command.Parameters.Add("@Status", SqlDbType.VarChar, 24).Value = request.Status;
                command.Parameters.Add("@Version", SqlDbType.Int).Value = request.Version;
                command.Parameters.Add("@SubmittedAtUtc", SqlDbType.DateTime2).Value = request.SubmittedAtUtc;
                command.ExecuteNonQuery();
            }
        }

        private static void InsertAudit(
            SqlConnection connection,
            SqlTransaction transaction,
            BenefitsChangeRequest request)
        {
            using (var command = new SqlCommand(
                @"INSERT INTO dbo.BenefitDecisionAudit
                    (Reference, ActorId, Outcome, ReasonCode, CorrelationId, OccurredAtUtc)
                  VALUES
                    (@Reference, @ActorId, @Outcome, @ReasonCode, @CorrelationId, @OccurredAtUtc);",
                connection, transaction))
            {
                command.Parameters.Add("@Reference", SqlDbType.VarChar, 40).Value = request.Reference;
                command.Parameters.Add("@ActorId", SqlDbType.VarChar, 24).Value = request.EmployeeId;
                command.Parameters.Add("@Outcome", SqlDbType.VarChar, 24).Value = request.Status;
                command.Parameters.Add("@ReasonCode", SqlDbType.VarChar, 48).Value = "ELIGIBLE_FOR_REVIEW";
                command.Parameters.Add("@CorrelationId", SqlDbType.VarChar, 80).Value = request.CorrelationId;
                command.Parameters.Add("@OccurredAtUtc", SqlDbType.DateTime2).Value = request.SubmittedAtUtc;
                command.ExecuteNonQuery();
            }
        }

        private static BenefitsChangeRequest ReadRequest(SqlDataReader reader)
        {
            return new BenefitsChangeRequest
            {
                Reference = reader.GetString(0),
                EmployeeId = reader.GetString(1),
                PlanCode = reader.GetString(2),
                EffectiveDate = reader.GetDateTime(3),
                CorrelationId = reader.GetString(4),
                Status = reader.GetString(5),
                Version = reader.GetInt32(6),
                SubmittedAtUtc = reader.GetDateTime(7)
            };
        }

        private static bool SameRequest(BenefitsChangeRequest left, BenefitsChangeRequest right)
        {
            return String.Equals(left.EmployeeId, right.EmployeeId, StringComparison.Ordinal) &&
                   String.Equals(left.PlanCode, right.PlanCode, StringComparison.Ordinal) &&
                   left.EffectiveDate.Date == right.EffectiveDate.Date;
        }
    }
}
