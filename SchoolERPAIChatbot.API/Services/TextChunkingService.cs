using SchoolERPAIChatbot.API.Models.Documents;
using SchoolERPAIChatbot.API.Services.Interfaces;

namespace SchoolERPAIChatbot.API.Services.Documents;

public class TextChunkingService : ITextChunkingService
{
    public List<DocumentChunk> CreateChunks(ExtractedDocument document,
        int maxCharacters = 2000, int overlapCharacters = 200)
    {
        if (document == null)
            throw new ArgumentNullException(nameof(document));

        if (maxCharacters <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCharacters));

        if (overlapCharacters < 0 ||
            overlapCharacters >= maxCharacters)
        {
            throw new ArgumentOutOfRangeException(
                nameof(overlapCharacters),
                "Overlap must be smaller than the maximum chunk size.");
        }

        var chunks = new List<DocumentChunk>();

        foreach (var segment in document.Segments)
        {
            var text = segment.Text?.Trim();

            if (string.IsNullOrWhiteSpace(text))
                continue;

            var pieces = SplitText(text, maxCharacters, overlapCharacters);

            foreach (var piece in pieces)
            {
                chunks.Add(new DocumentChunk
                {
                    ChunkNumber = chunks.Count + 1,
                    DocumentName = document.FileName,
                    PageNumber = segment.PageNumber,
                    Content = piece
                });
            }
        }

        return chunks;
    }

    private static List<string> SplitText(string text, int maxCharacters, int overlapCharacters)
    {
        var result = new List<string>();

        int start = 0;

        while (start < text.Length)
        {
            int end = Math.Min(start + maxCharacters, text.Length);

            // Prefer ending at a word boundary.
            if (end < text.Length)
            {
                int lastSpace = text.LastIndexOf(' ', end - 1, end - start);

                if (lastSpace > start)
                    end = lastSpace;
            }

            string chunk = text[start..end].Trim();

            if (!string.IsNullOrWhiteSpace(chunk))
                result.Add(chunk);

            if (end >= text.Length)
                break;

            int nextStart = Math.Max(
                start + 1,
                end - overlapCharacters);

            // Avoid starting in the middle of a word.
            int nextSpace = text.IndexOf(' ', nextStart);

            start = nextSpace >= 0 ? nextSpace + 1 : nextStart;
        }

        return result;
    }
}