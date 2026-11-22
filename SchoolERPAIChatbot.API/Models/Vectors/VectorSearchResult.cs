namespace SchoolERPAIChatbot.API.Models.Vectors
{
    public class VectorSearchResult
    {
        public Guid DocumentId { get; set; }

        public string DocumentName { get; set; } = string.Empty;

        public int ChunkNumber { get; set; }

        public int? PageNumber { get; set; }

        public string Text { get; set; } = string.Empty;

        public double Score { get; set; }
    }
}
