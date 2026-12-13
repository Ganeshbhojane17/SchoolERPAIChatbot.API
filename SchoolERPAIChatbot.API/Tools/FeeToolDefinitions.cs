
using OpenAI.Responses;

namespace SchoolERPAIChatbot.API.Tools
{
    public static class FeeToolDefinitions
    {
#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        public static FunctionTool GetStudentFeeDetailsTool()
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        {
#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            return ResponseTool.CreateFunctionTool(
                functionName: "get_student_fee_details",

                functionDescription:
                    "Retrieve a student's fee summary and payment " +
                    "history for a specified academic year. " +
                    "Returns total fee, successfully paid amount, " +
                    "outstanding amount and pending payments.",

                functionParameters: BinaryData.FromBytes(
                    """
                    {
                      "type": "object",
                      "properties": {
                        "studentId": {
                          "type": "integer",
                          "description": "The ID of the student."
                        },
                        "academicYear": {
                          "type": "string",
                          "description": "Academic year in YYYY-YYYY format, for example 2026-2027."
                        }
                      },
                      "required": [
                        "studentId",
                        "academicYear"
                      ],
                      "additionalProperties": false
                    }
                    """u8.ToArray()),

                strictModeEnabled: true
            );
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        }
    }
}
