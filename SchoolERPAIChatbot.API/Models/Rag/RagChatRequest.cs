namespace SchoolERPAIChatbot.API.Models.Rag
{
    public class RagChatRequest
    {
        public string Question { get; set; } = string.Empty;

        public int TopK { get; set; } = 3;
    }
}
