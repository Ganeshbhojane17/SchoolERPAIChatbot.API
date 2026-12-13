
using System.Text.Json;
using OpenAI.Responses;
using SchoolERPAIChatbot.API.Tools;

namespace SchoolERPAIChatbot.API.Agents.Tools
{
    public class StudentAgentTool : IAgentTool
    {
        private readonly StudentTools _studentTools;

        public StudentAgentTool(StudentTools studentTools)
        {
            _studentTools = studentTools;
        }

        public string Name => "get_student_details";

#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        public FunctionTool Definition =>
            StudentToolDefinitions.GetStudentDetailsTool();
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

            return await _studentTools.GetStudentDetailsAsync(
                studentId,
                cancellationToken);
        }
    }
}
