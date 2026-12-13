
using System.Text.Json;
using OpenAI.Responses;

namespace SchoolERPAIChatbot.API.Agents.Tools
{
    public class AgentToolRegistry
    {
        private readonly Dictionary<string, IAgentTool> _tools;

        public AgentToolRegistry(IEnumerable<IAgentTool> tools)
        {
            _tools = new Dictionary<string, IAgentTool>(
                StringComparer.Ordinal);

            foreach (var tool in tools)
            {
                if (!_tools.TryAdd(tool.Name, tool))
                {
                    throw new InvalidOperationException(
                        $"Duplicate agent tool name: {tool.Name}");
                }
            }
        }

#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        public IReadOnlyList<FunctionTool> GetDefinitions()
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        {
            return _tools.Values
                .Select(tool => tool.Definition)
                .ToList();
        }

        public async Task<string> ExecuteAsync(
            string toolName,
            string argumentsJson,
            CancellationToken cancellationToken)
        {
            if (!_tools.TryGetValue(
                    toolName, out IAgentTool? tool))
            {
                throw new InvalidOperationException(
                    $"Tool '{toolName}' is not registered.");
            }

            using JsonDocument document =
                JsonDocument.Parse(argumentsJson);

            if (document.RootElement.ValueKind !=
                JsonValueKind.Object)
            {
                throw new ArgumentException(
                    "Tool arguments must be a JSON object.");
            }

            return await tool.ExecuteAsync(document.RootElement, cancellationToken);
        }
    }
}
