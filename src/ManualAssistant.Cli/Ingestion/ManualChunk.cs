namespace ManualAssistant.Cli.Ingestion;

// One section of a document: a Markdown heading section or one PDF page.
public sealed record ManualChunk(string Id, string Source, string Section, int? Page, string Text)
{
    // A human-readable reference, shown next to search results and answers.
    public string Citation => Page is null ? $"{Source} > {Section}" : $"{Source} > page {Page}";
}