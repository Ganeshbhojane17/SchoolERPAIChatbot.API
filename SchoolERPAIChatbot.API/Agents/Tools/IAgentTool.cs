using OpenAI.Responses;
using System.Text.Json;

namespace SchoolERPAIChatbot.API.Agents.Tools
{
    public interface IAgentTool
    {
        string Name { get; }
#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        FunctionTool Definition { get; }
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

        Task<string> ExecuteAsync(JsonElement arguments,
            CancellationToken cancellationToken);
    }
}
