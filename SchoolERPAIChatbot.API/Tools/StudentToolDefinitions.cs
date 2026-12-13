
using OpenAI.Responses;

namespace SchoolERPAIChatbot.API.Tools
{
    public static class StudentToolDefinitions
    {
        #pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        public static FunctionTool GetStudentDetailsTool()
        #pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        {
            #pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            return ResponseTool.CreateFunctionTool(
                functionName: "get_student_details",

                functionDescription:
                    "Retrieve student information including " +
                    "student name, class, section, roll number " +
                    "and academic year using the student ID.",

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
