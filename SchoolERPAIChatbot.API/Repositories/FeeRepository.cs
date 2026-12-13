
using System.Data;
using Dapper;
using SchoolERPAIChatbot.API.Models.Fees;
using SchoolERPAIChatbot.API.Repositories.Interfaces;

namespace SchoolERPAIChatbot.API.Repositories
{
    public class FeeRepository : IFeeRepository
    {
        private readonly IDbConnection _connection;

        public FeeRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<StudentFeeSummary?> GetStudentFeeDetailsAsync(
            int studentId, string academicYear, CancellationToken cancellationToken)
        {
            const string sql = """
                -- Result set 1: Fee summary
                SELECT
                    sf.StudentId,
                    sf.AcademicYear,
                    SUM(sf.TotalFee) AS TotalFee,

                    SUM(COALESCE(payment.PaidAmount, 0))
                        AS PaidAmount,

                    SUM(sf.TotalFee)
                        - SUM(COALESCE(payment.PaidAmount, 0))
                        AS OutstandingAmount,

                    SUM(COALESCE(payment.SuccessfulPayments, 0))
                        AS SuccessfulPaymentCount,

                    SUM(COALESCE(payment.PendingPayments, 0))
                        AS PendingPaymentCount

                FROM StudentFees sf

                OUTER APPLY
                (
                    SELECT
                        SUM(
                            CASE
                                WHEN PaymentStatus = 'Success'
                                THEN AmountPaid
                                ELSE 0
                            END
                        ) AS PaidAmount,

                        SUM(
                            CASE
                                WHEN PaymentStatus = 'Success'
                                THEN 1
                                ELSE 0
                            END
                        ) AS SuccessfulPayments,

                        SUM(
                            CASE
                                WHEN PaymentStatus = 'Pending'
                                THEN 1
                                ELSE 0
                            END
                        ) AS PendingPayments

                    FROM FeePayments fp
                    WHERE fp.StudentFeeId = sf.Id
                ) payment

                WHERE sf.StudentId = @StudentId
                  AND sf.AcademicYear = @AcademicYear

                GROUP BY
                    sf.StudentId,
                    sf.AcademicYear;

                -- Result set 2: Payment history
                SELECT
                    fp.AmountPaid,
                    fp.PaymentDate,
                    fp.PaymentReference,
                    fp.PaymentStatus

                FROM FeePayments fp

                INNER JOIN StudentFees sf
                    ON sf.Id = fp.StudentFeeId

                WHERE sf.StudentId = @StudentId
                  AND sf.AcademicYear = @AcademicYear

                ORDER BY fp.PaymentDate DESC;
                """;

            var command = new CommandDefinition(
                sql,
                new
                {
                    StudentId = studentId,
                    AcademicYear = academicYear
                },
                cancellationToken: cancellationToken);

            using var multi = await _connection.QueryMultipleAsync(command);

            var summary = await multi.ReadSingleOrDefaultAsync<StudentFeeSummary>();

            if (summary == null)
            {
                return null;
            }

            var payments = await multi.ReadAsync<FeePayment>();

            summary.Payments = payments.ToList();

            return summary;
        }
    }
}
