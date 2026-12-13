
using OpenAI.Responses;

namespace SchoolERPAIChatbot.API.Tools
{
    public static class AttendanceToolDefinitions
    {
#pragma warning disable OPENAI001
        public static FunctionTool GetStudentAttendanceTool()
#pragma warning restore OPENAI001
        {
#pragma warning disable OPENAI001

            return ResponseTool.CreateFunctionTool(
                functionName: "get_student_attendance",

                functionDescription:
                    "Retrieve attendance information for a student " +
                    "for a specific calendar month and year. " +
                    "The student ID is required. " +
                    "The year and month must come from the user's " +
                    "message or conversation history. " +
                    "NEVER guess or assume the year or month. " +
                    "If either year or month is unknown, pass null " +
                    "for the missing value and do not retrieve attendance. " +
                    "Ask the user to provide the missing attendance period.",

                functionParameters: BinaryData.FromBytes(
                    """
                    {
                      "type": "object",
                      "properties": {
                        "studentId": {
                          "type": "integer",
                          "description": "The ID of the student."
                        },
                        "year": {
                          "type": ["integer", "null"],
                          "description": "The four-digit calendar year explicitly provided by the user or established in conversation history. Null if unknown. Never guess."
                        },
                        "month": {
                          "type": ["integer", "null"],
                          "description": "The calendar month from 1 to 12 explicitly provided by the user or established in conversation history. Null if unknown. Never guess."
                        }
                      },
                      "required": [
                        "studentId",
                        "year",
                        "month"
                      ],
                      "additionalProperties": false
                    }
                    """u8.ToArray()),

                strictModeEnabled: true
            );

#pragma warning restore OPENAI001
        }
    }
}
