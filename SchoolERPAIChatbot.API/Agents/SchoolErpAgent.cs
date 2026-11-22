
using System.Text.Json;
using OpenAI.Responses;
using SchoolERPAIChatbot.API.Tools;

namespace SchoolERPAIChatbot.API.Agents;

// Responses function-calling APIs are experimental in this SDK.
#pragma warning disable OPENAI001

public class SchoolErpAgent
{
    private readonly ResponsesClient _responsesClient;
    private readonly AttendanceTools _attendanceTools;
    private readonly IConfiguration _configuration;
    private const int MaxToolRounds = 5;

    public SchoolErpAgent(ResponsesClient responsesClient, AttendanceTools attendanceTools,
        IConfiguration configuration)
    {
        _responsesClient = responsesClient;
        _attendanceTools = attendanceTools;
        _configuration = configuration;
    }

    public async Task<string> AskAsync(string question, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException("Question cannot be empty.", nameof(question));
        }

        string model = _configuration["OpenAI:ChatModel"]?? throw new InvalidOperationException(
                "OpenAI:ChatModel is not configured.");

        // Conversation history for this one request.
        List<ResponseItem> inputItems =
        [
            ResponseItem.CreateUserMessageItem(question)
        ];

        FunctionTool attendanceTool = AttendanceToolDefinitions.GetStudentAttendanceTool();

        // Allow a limited number of tool-calling rounds.
        for (int round = 0; round < MaxToolRounds; round++)
        {
            var options = new CreateResponseOptions(model, inputItems)
            {
                Tools = { attendanceTool }
            };

            ResponseResult response = await _responsesClient.CreateResponseAsync(
                    options, cancellationToken);

            // Preserve the model's output, including its tool calls.
            inputItems.AddRange(response.OutputItems);

            var functionCalls = response.OutputItems.OfType<FunctionCallResponseItem>().ToList();

            // No function calls means the model has finished.
            if (functionCalls.Count == 0)
            {
                string answer = string.Join(
                    "\n",
                    response.OutputItems
                        .OfType<MessageResponseItem>()
                        .SelectMany(message => message.Content)
                        .Select(content => content.Text)
                        .Where(text => !string.IsNullOrWhiteSpace(text)));

                return answer;
            }

            // Execute every function requested in this response.
            foreach (var functionCall in functionCalls)
            {
                string toolResult;
                Console.WriteLine($"Tool requested: {functionCall.FunctionName}");
                Console.WriteLine($"Arguments: {functionCall.FunctionArguments}");

                switch (functionCall.FunctionName)
                {
                    case "get_student_attendance":
                        {
                            using JsonDocument arguments = JsonDocument.Parse(
                                    functionCall.FunctionArguments);

                            if (!arguments.RootElement.TryGetProperty(
                                    "studentId", out JsonElement studentIdElement)
                                || studentIdElement.ValueKind !=
                                    JsonValueKind.Number
                                || !studentIdElement.TryGetInt32(
                                    out int studentId))
                            {
                                throw new ArgumentException(
                                    "A valid studentId is required.");
                            }

                            toolResult = await _attendanceTools.GetStudentAttendanceAsync(
                                        studentId, cancellationToken);

                            break;
                        }

                    default: throw new InvalidOperationException($"Unknown tool: {functionCall.FunctionName}");
                }

                // Send the result associated with this exact tool-call ID.
                inputItems.Add(new FunctionCallOutputResponseItem(
                        functionCall.CallId, toolResult));
            }
        }

        throw new InvalidOperationException(
            "The agent exceeded the maximum number of tool rounds.");
    }
}

#pragma warning restore OPENAI001
