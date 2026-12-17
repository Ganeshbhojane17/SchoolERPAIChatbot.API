namespace SchoolERPAIChatbot.API.Models.Conversation
{
    public class ConversationListItem
    {
        public Guid ConversationId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; }
    }
}
