using System.Text.RegularExpressions;

namespace AskMyDocs.Rag;

public static class Chunker
{
    // ~1800 chars is roughly 450 tokens of English
    public static IEnumerable<(int? Page, string Text)> Chunk(
        IEnumerable<PageText> pages, int size = 1800, int overlap = 250)
    {
        foreach (var page in pages)
        {
            var t = Regex.Replace(page.Text, @"\s+", " ").Trim();
            int start = 0;
            while (start < t.Length)
            {
                int end = Math.Min(start + size, t.Length);
                if (end < t.Length)
                {
                    // prefer to cut at a space near the end instead of mid-word
                    int br = t.LastIndexOf(' ', end - 1, Math.Min(300, end - start));
                    if (br > start) end = br;
                }
                var piece = t[start..end].Trim();
                if (piece.Length > 0) yield return (page.Page, piece);
                if (end >= t.Length) break;
                start = Math.Max(end - overlap, start + 1);
            }
        }
    }
}
