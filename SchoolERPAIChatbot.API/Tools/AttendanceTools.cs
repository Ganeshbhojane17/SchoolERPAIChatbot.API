
namespace SchoolERPAIChatbot.API.Tools
{
    public class AttendanceTools
    {
        public Task<string> GetStudentAttendanceAsync(int studentId, CancellationToken cancellationToken)
        {
            // Temporary demo data.
            // Later, we will retrieve this from SQL Server.

            if (studentId <= 0)
            {
                throw new ArgumentException("Invalid student ID.");
            }

            var attendance = new
            {
                StudentId = studentId,
                TotalWorkingDays = 20,
                DaysPresent = 18,
                DaysAbsent = 2,
                AttendancePercentage = 90.0
            };

            string result = System.Text.Json.JsonSerializer.Serialize(attendance);

            return Task.FromResult(result);
        }
    }
}
