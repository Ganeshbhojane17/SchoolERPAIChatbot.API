namespace SchoolERPAIChatbot.API.Models.Documents
{
    public class ExtractedDocument
    {
        public string FileName { get; set; } = string.Empty;

        public string FileType { get; set; } = string.Empty;

        public int TotalSegments { get; set; }

        public List<ExtractedTextSegment> Segments { get; set; } = [];
    }
}
