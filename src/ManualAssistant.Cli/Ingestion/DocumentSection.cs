namespace ManualAssistant.Cli.Ingestion;

// One section of a document: a Markdown heading section or one PDF page.
public sealed record DocumentSection(
    string Source,
    string Title,
    int? Page,
    string Text
);