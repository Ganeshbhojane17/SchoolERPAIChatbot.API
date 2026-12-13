namespace SchoolERPAIChatbot.API.Models.Attendance
{
    public class AttendanceSummary
    {
        public int StudentId { get; set; }
        public int TotalRecordedDays { get; set; }
        public int DaysAttended { get; set; }

        public int DaysAbsent { get; set; }

        public int LateDays { get; set; }
        public decimal AttendancePercentage { get; set; }

    }
}
