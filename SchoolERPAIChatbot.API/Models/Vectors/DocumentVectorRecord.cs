namespace SchoolERPAIChatbot.API.Models.Vectors
{
    public class DocumentVectorRecord
    {
        public Guid DocumentId { get; set; }
        public Guid SchoolId { get; set; }

        public string DocumentName { get; set; } = string.Empty;

        public int ChunkNumber { get; set; }

        public int? PageNumber { get; set; }

        public string Text { get; set; } = string.Empty;

        public float[] Vector { get; set; } = [];
    }
}
