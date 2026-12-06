using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace AskMyDocs.Rag;

public record PageText(int? Page, string Text);

public static class TextExtractor
{
    public static List<PageText> Extract(Stream input, string extension)
    {
        // copy to memory so the stream is always seekable
        using var ms = new MemoryStream();
        input.CopyTo(ms);
        ms.Position = 0;

        return extension.ToLowerInvariant() switch
        {
            ".pdf" => FromPdf(ms),
            ".docx" => FromDocx(ms),
            _ => throw new NotSupportedException($"Unsupported file type: {extension}")
        };
    }

    static List<PageText> FromPdf(Stream s)
    {
        using var pdf = PdfDocument.Open(s);
        return pdf.GetPages()
            .Select(p => new PageText(p.Number, p.Text))
            .Where(p => !string.IsNullOrWhiteSpace(p.Text))
            .ToList();
    }

    static List<PageText> FromDocx(Stream s)
    {
        using var doc = WordprocessingDocument.Open(s, false);
        var paragraphs = doc.MainDocumentPart?.Document?.Body?.Descendants<Paragraph>()
                         .Select(p => p.InnerText) ?? Enumerable.Empty<string>();
        var text = string.Join("\n", paragraphs);
        return string.IsNullOrWhiteSpace(text) ? new() : new() { new PageText(null, text) };
    }
}
