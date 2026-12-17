namespace SchoolERPAIChatbot.API.Models.Documents
{
    public class DocumentMetadata
    {
        public Guid DocumentId { get; set; }

        public string DocumentName { get; set; } = string.Empty;

        public string FileType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public string StoragePath { get; set; } = string.Empty;

        public string Status { get; set; } = DocumentStatus.Pending.ToString();

        public int TotalChunks { get; set; }

        public string? ErrorMessage { get; set; }

        public string? UploadedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
