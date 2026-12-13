using SchoolERPAIChatbot.API.Models.Attendance;

namespace SchoolERPAIChatbot.API.Repositories.Interfaces
{
    public interface IAttendanceRepository
    {
        Task <AttendanceSummary> GetMonthlyAttendanceAsync(int studentId,
             DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);
    }
}
