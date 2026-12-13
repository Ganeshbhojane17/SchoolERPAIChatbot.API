
using System.Text.Json;

namespace SchoolERPAIChatbot.API.Tools
{
    public class StudentTools
    {
        public Task<string> GetStudentDetailsAsync(int studentId, CancellationToken cancellationToken)
        {
            if (studentId <= 0)
            {
                throw new ArgumentException("Invalid student ID.");
            }
            // Temporary demo data.
            // Later, retrieve this from SQL Server.
            var student = new
            {
                StudentId = studentId,
                StudentName = "Rahul Sharma",
                Class = "10",
                Section = "A",
                RollNumber = 15,
                AcademicYear = "2026-2027"
            };
            string result = JsonSerializer.Serialize(student);
            return Task.FromResult(result);
        }
    }
}
