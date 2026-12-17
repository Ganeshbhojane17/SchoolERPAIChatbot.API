namespace SchoolERPAIChatbot.API.Models.Conversation
{
    public class ConversationMessage
    {
        public long MessageId { get; set; }

        public Guid ConversationId { get; set; }

        public string Role { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
