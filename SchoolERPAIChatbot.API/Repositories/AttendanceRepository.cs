using Dapper;
using SchoolERPAIChatbot.API.Models.Attendance;
using SchoolERPAIChatbot.API.Repositories.Interfaces;
using System.Data;

namespace SchoolERPAIChatbot.API.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly IDbConnection _dbConnection;
        public AttendanceRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<AttendanceSummary> GetMonthlyAttendanceAsync(int studentId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            const string sql = """
                SELECT
                    StudentId,
                    COUNT(*) AS TotalRecordedDays,

                    SUM(CASE
                        WHEN Status IN ('Present', 'Late') THEN 1
                        ELSE 0
                    END) AS DaysAttended,

                    SUM(CASE
                        WHEN Status = 'Absent' THEN 1
                        ELSE 0
                    END) AS DaysAbsent,

                    SUM(CASE
                        WHEN Status = 'Late' THEN 1
                        ELSE 0
                    END) AS LateDays,

                    CAST(
                        100.0 *
                        SUM(CASE
                            WHEN Status IN ('Present', 'Late') THEN 1
                            ELSE 0
                        END)
                        / NULLIF(COUNT(*), 0)
                        AS DECIMAL(5,2)
                    ) AS AttendancePercentage

                FROM AttendanceRecords
                WHERE StudentId = @StudentId
                  AND AttendanceDate >= @FromDate
                  AND AttendanceDate < @ToDate
                GROUP BY StudentId;
                """;

            var command = new CommandDefinition(sql,
                new
                {
                    StudentId = studentId,
                    FromDate = fromDate,
                    ToDate = toDate
                },
                cancellationToken: cancellationToken);

            return await _dbConnection.QuerySingleOrDefaultAsync
                <AttendanceSummary>(command);
        }
    }
}
