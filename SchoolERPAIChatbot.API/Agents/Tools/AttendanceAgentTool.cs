
using System.Text.Json;
using OpenAI.Responses;
using SchoolERPAIChatbot.API.Tools;

namespace SchoolERPAIChatbot.API.Agents.Tools
{
    public class AttendanceAgentTool : IAgentTool
    {
        private readonly AttendanceTools _attendanceTools;

        public AttendanceAgentTool(
            AttendanceTools attendanceTools)
        {
            _attendanceTools = attendanceTools;
        }

        public string Name => "get_student_attendance";

#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        public FunctionTool Definition =>
            AttendanceToolDefinitions.GetStudentAttendanceTool();
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.


        public async Task<string> ExecuteAsync(
            JsonElement arguments,
            CancellationToken cancellationToken)
        {
            if (!arguments.TryGetProperty(
                    "studentId", out JsonElement studentElement)
                || !studentElement.TryGetInt32(out int studentId)
                || studentId <= 0)
            {
                return "A valid student ID is required.";
            }

            if (!arguments.TryGetProperty(
                    "year", out JsonElement yearElement)
                || yearElement.ValueKind == JsonValueKind.Null
                || !yearElement.TryGetInt32(out int year))
            {
                return "ATTENDANCE_PERIOD_REQUIRED: " +
                       "The attendance year is missing. " +
                       "Ask the user which year they want to check. " +
                       "Do not assume a year.";
            }

            if (!arguments.TryGetProperty(
                    "month", out JsonElement monthElement)
                || monthElement.ValueKind == JsonValueKind.Null
                || !monthElement.TryGetInt32(out int month))
            {
                return "ATTENDANCE_PERIOD_REQUIRED: " +
                       "The attendance month is missing. " +
                       "Ask the user which month they want to check. " +
                       "Do not assume a month.";
            }

            if (year < 2000 || year > 2100 ||
                month < 1 || month > 12)
            {
                return "INVALID_ATTENDANCE_PERIOD: " +
                       "The supplied attendance month or year is invalid. " +
                       "Ask the user to provide a valid month and year.";
            }

            return await _attendanceTools.GetStudentAttendanceAsync(
                studentId,
                year,
                month,
                cancellationToken);
        }

    }
}
