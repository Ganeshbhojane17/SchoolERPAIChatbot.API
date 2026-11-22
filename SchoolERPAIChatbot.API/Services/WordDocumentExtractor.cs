
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using SchoolERPAIChatbot.API.Models.Documents;

namespace SchoolERPAIChatbot.API.Services
{
    public class WordDocumentExtractor
    {
        public ExtractedDocument Extract(Stream stream, string fileName)
        {
            var extractedDocument = new ExtractedDocument
            {
                FileName = fileName,
                FileType = "DOCX"
            };

            using WordprocessingDocument document =
                WordprocessingDocument.Open(stream, false);

            var body = document.MainDocumentPart?.Document.Body;

            if (body == null)
            {
                throw new InvalidOperationException(
                    "Invalid Word document.");
            }

            int sequence = 1;

            foreach (var paragraph in body.Descendants<Paragraph>())
            {
                string text = paragraph.InnerText;

                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                extractedDocument.Segments.Add(
                    new ExtractedTextSegment
                    {
                        SequenceNumber = sequence++,
                        PageNumber = null,
                        Text = text.Trim()
                    });
            }

            extractedDocument.TotalSegments =
                extractedDocument.Segments.Count;

            return extractedDocument;
        }
    }
}
