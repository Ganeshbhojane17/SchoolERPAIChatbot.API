using SchoolERPAIChatbot.API.Models.Attendance;
using SchoolERPAIChatbot.API.Repositories.Interfaces;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        public AttendanceService(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<AttendanceSummary?> GetMonthlyAttendanceAsync(int studentId, 
            int year, int month, CancellationToken cancellationToken)
        {
            if(studentId <= 0)
            {
                throw new ArgumentException("StudentId must be greater than zero.", nameof(studentId));
            }
            if (year < 2000 || year > 2100)
            {
                throw new ArgumentOutOfRangeException(nameof(year));
            }

            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(month));
            }
            DateTime fromDate = new(year, month, 1);
            DateTime toDate = fromDate.AddMonths(1);

            return await _attendanceRepository.GetMonthlyAttendanceAsync(studentId, 
                fromDate, toDate, cancellationToken);
        }
    }
}
