
using System.Text.Json;
using OpenAI.Responses;
using SchoolERPAIChatbot.API.Tools;

namespace SchoolERPAIChatbot.API.Agents.Tools
{
    public class FeeAgentTool : IAgentTool
    {
        private readonly FeeTools _feeTools;

        public FeeAgentTool(FeeTools feeTools)
        {
            _feeTools = feeTools;
        }

        public string Name => "get_student_fee_details";

#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        public FunctionTool Definition =>
            FeeToolDefinitions.GetStudentFeeDetailsTool();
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
                throw new ArgumentException(
                    "A valid studentId is required.");
            }

            if (!arguments.TryGetProperty(
                    "academicYear", out JsonElement yearElement)
                || yearElement.ValueKind != JsonValueKind.String)
            {
                throw new ArgumentException(
                    "A valid academicYear is required.");
            }

            string academicYear = yearElement.GetString()!;

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                    academicYear,
                    @"^\d{4}-\d{4}$"))
            {
                throw new ArgumentException(
                    "Academic year must be in YYYY-YYYY format.");
            }

            return await _feeTools.GetStudentFeeDetailsAsync(
                studentId,
                academicYear,
                cancellationToken);
        }
    }
}
