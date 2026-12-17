using System.Text;

namespace ManualAssistant.Cli.Ingestion;
public sealed class MarkdownLoader : IDocumentLoader
{
    public bool CanLoad(string path)
    {
        var extension = Path.GetExtension(path);
        return extension.Equals(".md", StringComparison.OrdinalIgnoreCase) ||
        extension.Equals(".txt", StringComparison.OrdinalIgnoreCase);
    }
    
    public IEnumerable<DocumentSection> Load(string path)
    {
        var source = Path.GetFileName(path);
        var title = "Introduction";
        var body = new StringBuilder();
        foreach (var line in File.ReadLines(path))
        {
            if (line.StartsWith('#'))
            {
                // A new heading starts: return the section we collected so far.
                if (!string.IsNullOrWhiteSpace(body.ToString()))
                {
                    yield return new DocumentSection(
                    source, title, null, body.ToString().Trim());
                }
                title = line.TrimStart('#').Trim();
                body.Clear();
            }
            else
            {
                body.AppendLine(line);
            }
        }

        // The last section has no heading after it.
        if (!string.IsNullOrWhiteSpace(body.ToString()))
        {
            yield return new DocumentSection(
            source, title, null, body.ToString().Trim());
        }
    }
}