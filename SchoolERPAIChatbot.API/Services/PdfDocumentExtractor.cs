
using SchoolERPAIChatbot.API.Models.Documents;
using UglyToad.PdfPig;

namespace SchoolERPAIChatbot.API.Services
{
    public class PdfDocumentExtractor
    {
        public ExtractedDocument Extract(Stream stream, string fileName)
        {
            var extractedDocument = new ExtractedDocument
            {
                FileName = fileName,
                FileType = "PDF"
            };

            using PdfDocument document = PdfDocument.Open(stream);

            int sequence = 1;

            foreach (var page in document.GetPages())
            {
                string text = page.Text;

                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                extractedDocument.Segments.Add(
                    new ExtractedTextSegment
                    {
                        SequenceNumber = sequence++,
                        PageNumber = page.Number,
                        Text = text.Trim()
                    });
            }

            extractedDocument.TotalSegments = extractedDocument.Segments.Count;

            return extractedDocument;
        }
    }
}
