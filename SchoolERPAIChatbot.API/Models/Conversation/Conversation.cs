namespace SchoolERPAIChatbot.API.Models.Conversation
{
    public class Conversation
    {
        public Guid ConversationId { get; set; }

        public string? UserId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
