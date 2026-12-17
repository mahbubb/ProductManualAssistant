using Microsoft.Extensions.VectorData;
namespace ManualAssistant.Cli.Search;
// One chunk as it is stored in the vector store.
public sealed class ManualChunkRecord
{
    [VectorStoreKey]
    public string Id { get; set; } = string.Empty;
    // Indexed = can be used in filters.
    [VectorStoreData(IsIndexed = true)]
    public string Product { get; set; } = string.Empty;
    [VectorStoreData(IsIndexed = true)]
    public string Source { get; set; } = string.Empty;
    [VectorStoreData]
    public string Section { get; set; } = string.Empty;
    [VectorStoreData]
    public int? Page { get; set; }
    [VectorStoreData]
    public string Text { get; set; } = string.Empty;
    // 768 = the size of nomic-embed-text vectors.
    [VectorStoreVector(768, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public ReadOnlyMemory<float>? Vector { get; set; }
    public string Citation =>
    Page is null ? $"{Source} > {Section}" : $"{Source} > page {Page}";
}