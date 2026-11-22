namespace SchoolERPAIChatbot.API.Models.Documents
{
    public class ExtractedTextSegment
    {
        public int SequenceNumber { get; set; }

        public int? PageNumber { get; set; }

        public string Text { get; set; } = string.Empty;
    }
}
