using Microsoft.Extensions.AI;

namespace ManualAssistant.Cli.Ingestion;
public sealed class ManualIngestor(
IEmbeddingGenerator<string, Embedding<float>> generator,
IEnumerable<IDocumentLoader> loaders,
TextChunker chunker)
{
    private const int BatchSize = 16;
    // Steps 1-3 of the pipeline: load, chunk, add metadata.
    public List<ManualChunk> LoadAndChunk(string folder)
    {
        var chunks = new List<ManualChunk>();
        foreach (var path in Directory.EnumerateFiles(folder).Order())
        {
            var loader = loaders.FirstOrDefault(l => l.CanLoad(path));
            if (loader is null)
            {
                Console.WriteLine($"Skipped (unsupported file): {Path.GetFileName(path)}");
                continue;
            }
            
            var chunkNumber = 0;
            foreach (var section in loader.Load(path))
            {
                foreach (var text in chunker.Split(section.Text))
                {
                    chunks.Add(new ManualChunk(
                    Id: $"{section.Source}#{chunkNumber++}",
                    Source: section.Source,
                    Section: section.Title,
                    Page: section.Page,
                    Text: text));
                }
            }
        }
        return chunks;
    }
    // Step 4 of the pipeline: embed all chunks in batches.
    public async Task<List<EmbeddedChunk>> EmbedAsync(IReadOnlyList<ManualChunk> chunks)
    {
        var result = new List<EmbeddedChunk>(chunks.Count);
        foreach (var batch in chunks.Chunk(BatchSize))
        {
            // Contextual header: the file and section name help the
            // embedding model understand what the chunk is about.
            var inputs = batch.Select(c => $"{c.Source} | {c.Section}\n{c.Text}");
            var embeddings = await generator.GenerateAsync(inputs);
            for (var i = 0; i < batch.Length; i++)
            {
                result.Add(new EmbeddedChunk(batch[i], embeddings[i].Vector));
            }
            Console.WriteLine($"Embedded {result.Count}/{chunks.Count} chunks");
        }
        return result;
    }
}