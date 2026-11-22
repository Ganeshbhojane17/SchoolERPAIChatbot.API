
using OpenAI.Responses;

namespace SchoolERPAIChatbot.API.Tools
{
    public static class AttendanceToolDefinitions
    {
        #pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        public static FunctionTool GetStudentAttendanceTool()
        #pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        {
           #pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            return ResponseTool.CreateFunctionTool(
                functionName: "get_student_attendance",

                functionDescription:
                    "Retrieve attendance information for a student " +
                    "using the student ID.",

                functionParameters: BinaryData.FromBytes(
                    """
                    {
                      "type": "object",
                      "properties": {
                        "studentId": {
                          "type": "integer",
                          "description": "The ID of the student."
                        }
                      },
                      "required": ["studentId"],
                      "additionalProperties": false
                    }
                    """u8.ToArray()),

                strictModeEnabled: true
            );
            #pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        }
    }
}
