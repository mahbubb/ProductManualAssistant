namespace ManualAssistant.Cli.Ingestion;

public interface IDocumentLoader
{
    bool CanLoad (string path);
    IEnumerable<DocumentSection> Load(string path);
}