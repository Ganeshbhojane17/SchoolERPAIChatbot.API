namespace SchoolERPAIChatbot.API.Models.Documents
{
    public class DocumentChunk
    {
        public int ChunkNumber { get; set; }

        public string DocumentName { get; set; } = string.Empty;

        public int? PageNumber { get; set; }

        public string Content { get; set; } = string.Empty;

        public int CharacterCount => Content.Length;
    }
}
