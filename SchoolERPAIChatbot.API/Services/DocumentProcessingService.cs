
using SchoolERPAIChatbot.API.Models.Documents;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Services
{
    public class DocumentProcessingService : IDocumentProcessingService
    {
        private readonly PdfDocumentExtractor _pdfExtractor;
        private readonly WordDocumentExtractor _wordExtractor;

        public DocumentProcessingService(PdfDocumentExtractor pdfExtractor,
            WordDocumentExtractor wordExtractor)
        {
            _pdfExtractor = pdfExtractor;
            _wordExtractor = wordExtractor;
        }

        public ExtractedDocument ExtractDocument(Stream stream, string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLowerInvariant();

            return extension switch
            {
                ".pdf" => _pdfExtractor.Extract(stream, fileName),

                ".docx" => _wordExtractor.Extract(stream, fileName),

                _ => throw new NotSupportedException(
                    "Only PDF and DOCX files are supported.")
            };
        }
    }
}
