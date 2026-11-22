using SchoolERPAIChatbot.API.Models.Documents;

namespace SchoolERPAIChatbot.API.Models.Responses
{
    public class DocumentExtractionResponse
    {
        public string FileName { get; set; } = string.Empty;

        public string FileType { get; set; } = string.Empty;

        public int TotalSegments { get; set; }

        public int TotalCharacters { get; set; }

        public List<ExtractedTextSegment> Segments { get; set; } = [];
    }
}
