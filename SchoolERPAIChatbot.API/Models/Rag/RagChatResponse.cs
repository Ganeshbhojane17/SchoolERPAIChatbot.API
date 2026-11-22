namespace SchoolERPAIChatbot.API.Models.Rag
{
    public class RagChatResponse
    {
        public string Question { get; set; } = string.Empty;

        public string Answer { get; set; } = string.Empty;

        public List<RagSource> Sources { get; set; } = [];
    }

    public class RagSource
    {
        public Guid DocumentId { get; set; }

        public string DocumentName { get; set; } = string.Empty;

        public int ChunkNumber { get; set; }

        public int? PageNumber { get; set; }

        public double SimilarityScore { get; set; }

    }
}
