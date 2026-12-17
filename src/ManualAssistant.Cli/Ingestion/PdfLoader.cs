using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
namespace ManualAssistant.Cli.Ingestion;
public sealed class PdfLoader : IDocumentLoader
{
    public bool CanLoad(string path) =>
    Path.GetExtension(path).Equals(".pdf", StringComparison.OrdinalIgnoreCase);
    public IEnumerable<DocumentSection> Load(string path)
    {
        var source = Path.GetFileName(path);
        using var pdf = PdfDocument.Open(path);
        foreach (var page in pdf.GetPages())
        {
        // Reads the words in a natural reading order.
            var text = ContentOrderTextExtractor.GetText(page);
            if (!string.IsNullOrWhiteSpace(text))
            {
                yield return new DocumentSection(
                source, $"Page {page.Number}", page.Number, text.Trim());
            }
        }
    }
}