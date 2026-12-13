using SchoolERPAIChatbot.API.Models.Attendance;

namespace SchoolERPAIChatbot.API.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceSummary?> GetMonthlyAttendanceAsync(
            int studentId, int year, int month, CancellationToken cancellationToken);
    }
}
