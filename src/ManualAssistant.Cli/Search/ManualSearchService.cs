using ManualAssistant.Cli.Ingestion;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
namespace ManualAssistant.Cli.Search;
public sealed class ManualSearchService(
    VectorStore vectorStore,
    IEmbeddingGenerator<string, Embedding<float>> generator
)
{
    private const string CollectionName = "manuals";
    private readonly VectorStoreCollection<string, ManualChunkRecord> _collection =
    vectorStore.GetCollection<string, ManualChunkRecord>(CollectionName);
    // Product names in the store, e.g. "aerovac-v8". Empty until IndexAsync runs.
    public IReadOnlyList<string> Products { get; private set; } = [];
    public bool HasData => Products.Count > 0;
    // Save embedded chunks into the vector store.
    public async Task IndexAsync(IEnumerable<EmbeddedChunk> chunks)
    {
        await _collection.EnsureCollectionExistsAsync();
        var records = chunks.Select(ToRecord).ToList();
        await _collection.UpsertAsync(records);
        Products = records
        .Select(r => r.Product)
        .Concat(Products)
        .Distinct()
        .Order()
        .ToList();
    }

    // Find the chunks closest to the question, optionally for one product only.
    public async Task<List<SearchHit>> SearchAsync(
    string question, int top = 3, string? product = null)
    {
        var questionVector = await generator.GenerateVectorAsync(question);

        var options = new VectorSearchOptions<ManualChunkRecord>();

        if (product is not null)
        {
            options.Filter = r => r.Product == product;
        }

        var hits = new List<SearchHit>();

        await foreach (var result in _collection.SearchAsync(questionVector, top, options))
        {
            hits.Add(new SearchHit(result.Record, result.Score ?? 0));
        }

        return hits;
    }

    // Convert our ingestion type into the storage type.
    private static ManualChunkRecord ToRecord(EmbeddedChunk embedded) => new()
    {
        Id = embedded.Chunk.Id,
        Product = Path.GetFileNameWithoutExtension(embedded.Chunk.Source),
        Source = embedded.Chunk.Source,
        Section = embedded.Chunk.Section,
        Page = embedded.Chunk.Page,
        Text = embedded.Chunk.Text,
        Vector = embedded.Vector
    };
}