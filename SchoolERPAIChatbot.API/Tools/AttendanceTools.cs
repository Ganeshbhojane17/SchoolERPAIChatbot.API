
using SchoolERPAIChatbot.API.Services;
using SchoolERPAIChatbot.API.Services.Interfaces;
using System.Text.Json;

namespace SchoolERPAIChatbot.API.Tools
{
    public class AttendanceTools
    {
        private readonly IAttendanceService _attendanceService;
        public AttendanceTools(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }
        public async Task<string> GetStudentAttendanceAsync(int studentId, int year, int month,
            CancellationToken cancellationToken)
        {
            var attendance = await _attendanceService.GetMonthlyAttendanceAsync(studentId,
                year, month, cancellationToken); 

            if(attendance == null)
            {
                return JsonSerializer.Serialize(new 
                { 
                    StudentId = studentId,
                    Message = "No attendance records found for the specified month."
                });
            }
            return JsonSerializer.Serialize(attendance);
        }
    }
}
