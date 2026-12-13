
using OpenAI.Responses;
using SchoolERPAIChatbot.API.Agents.Tools;

namespace SchoolERPAIChatbot.API.Agents;

// Responses function-calling APIs are experimental in this SDK.
#pragma warning disable OPENAI001

public class SchoolErpAgent
{
    private readonly ResponsesClient _responsesClient;
    private readonly AgentToolRegistry _toolRegistry;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SchoolErpAgent> _logger;

    private const int MaxToolRounds = 5;
    private const int MaxToolCalls = 10;

    private const string AgentInstructions = """
        You are the School ERP AI Assistant.

        You help users with:
        1. Student information.
        2. Student attendance.
        3. Student fee information.
        4. School-related information available through registered tools.

        GENERAL RULES:

        - Be polite, clear and professional.
        - Give concise, easy-to-understand answers.
        - Never invent student information, attendance records or fee details.
        - Use registered tools whenever actual school database information is required.
        - Do not claim that information was retrieved unless the relevant tool returned it.
        - If a tool fails, clearly communicate that the information could not be retrieved.
        - Never invent a tool failure.

        ATTENDANCE RULES:

        - Attendance is retrieved month by month.
        - A valid student ID, calendar month and calendar year are required.
        - Never assume or invent a missing month or year.
        - Use month and year only when explicitly supplied by the user
          or established in the available conversation context.
        - If the user asks for attendance without specifying the period,
          ask which month and year they want.
        - Do not call the attendance tool with guessed dates.
        - If only the month or only the year is known, ask for the missing value.
        - If the user provides the missing information in a follow-up,
          combine it with the earlier student ID and retrieve attendance.
        - Do not ask again for information already provided in the conversation.

        TOOL EXECUTION RULES:

        - Use the appropriate registered tool for database information.
        - Respect tool validation messages.
        - Never treat missing information as a database failure.
        - Never expose internal exception details or implementation information.

        RESPONSE FORMATTING:

        - Use clear headings when appropriate.
        - Use bullet points for lists.
        - Format dates and currency clearly.
        - Highlight important values using Markdown bold formatting.
        - Do not expose raw JSON or internal tool arguments.
        """;

    public SchoolErpAgent(
        ResponsesClient responsesClient,
        AgentToolRegistry toolRegistry,
        IConfiguration configuration,
        ILogger<SchoolErpAgent> logger)
    {
        _responsesClient = responsesClient;
        _toolRegistry = toolRegistry;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> AskAsync(
        string question,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException(
                "Question cannot be empty.",
                nameof(question));
        }

        string model =
            _configuration["OpenAI:ChatModel"]
            ?? throw new InvalidOperationException(
                "OpenAI:ChatModel is not configured.");

        List<ResponseItem> inputItems =
        [
            ResponseItem.CreateSystemMessageItem(AgentInstructions),
            ResponseItem.CreateUserMessageItem(question)
        ];

        var toolDefinitions = _toolRegistry.GetDefinitions();

        int totalToolCalls = 0;

        for (int round = 0; round < MaxToolRounds; round++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var options = new CreateResponseOptions(
                model,
                inputItems);

            foreach (var toolDefinition in toolDefinitions)
            {
                options.Tools.Add(toolDefinition);
            }

            ResponseResult response =
                await _responsesClient.CreateResponseAsync(
                    options,
                    cancellationToken);

            inputItems.AddRange(response.OutputItems);

            var functionCalls = response.OutputItems
                .OfType<FunctionCallResponseItem>()
                .ToList();

            if (functionCalls.Count == 0)
            {
                string answer = string.Join(
                    "\n",
                    response.OutputItems
                        .OfType<MessageResponseItem>()
                        .SelectMany(message => message.Content)
                        .Select(content => content.Text)
                        .Where(text =>
                            !string.IsNullOrWhiteSpace(text)));

                return answer;
            }

            foreach (var functionCall in functionCalls)
            {
                totalToolCalls++;

                if (totalToolCalls > MaxToolCalls)
                {
                    throw new InvalidOperationException(
                        "Maximum tool-call limit exceeded.");
                }

                cancellationToken.ThrowIfCancellationRequested();

                _logger.LogInformation(
                    "AI requested tool: {ToolName}",
                    functionCall.FunctionName);

                string argumentsJson =
                    functionCall.FunctionArguments.ToString();

                string toolResult;

                try
                {
                    toolResult = await _toolRegistry.ExecuteAsync(
                        functionCall.FunctionName,
                        argumentsJson,
                        cancellationToken);

                    _logger.LogInformation(
                        "Tool execution completed: {ToolName}",
                        functionCall.FunctionName);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (ArgumentException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Tool validation failed: {ToolName}",
                        functionCall.FunctionName);

                    toolResult =
                        "The tool received invalid information. " +
                        "Ask the user for the missing or corrected information. " +
                        "Do not assume or invent values.";
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Tool execution failed: {ToolName}",
                        functionCall.FunctionName);

                    toolResult =
                        "TOOL_EXECUTION_FAILED: The requested database operation " +
                        "could not be completed. Clearly inform the user that " +
                        "the operation failed. Do not invent results.";
                }

                inputItems.Add(
                    new FunctionCallOutputResponseItem(
                        functionCall.CallId,
                        toolResult));
            }
        }

        throw new InvalidOperationException(
            "The agent exceeded the maximum number of tool rounds.");
    }
}

#pragma warning restore OPENAI001
