namespace SchoolERPAIChatbot.API.Models.Conversation
{
    public class ConversationChatResponse
    {
        public Guid ConversationId { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Answer { get; set; } = string.Empty;
    }
}
