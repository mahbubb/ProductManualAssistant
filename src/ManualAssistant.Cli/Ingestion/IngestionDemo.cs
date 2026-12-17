using System.Diagnostics;
using System.Numerics.Tensors;
using ManualAssistant.Cli.Ingestion;
using Microsoft.Extensions.AI;

namespace ManualAssistant.Cli;
public static class IngestionDemo
{
    public static async Task RunAsync(
    ManualIngestor ingestor,
    IEmbeddingGenerator<string, Embedding<float>> generator,
    string manualsFolder)
    {
        var folder = Path.GetFullPath(manualsFolder);
        if (!Directory.Exists(folder))
        {
            Console.WriteLine($"Folder not found: {folder}");
            Console.WriteLine("Run the app from the repository root folder.");
            return;
        }

        var stopwatch = Stopwatch.StartNew();

        // 1. Load and chunk
        Console.WriteLine($"\n--- Loading manuals from {folder} ---");
        var chunks = ingestor.LoadAndChunk(folder);
        foreach (var group in chunks.GroupBy(c => c.Source))
        {
            Console.WriteLine($"{group.Key,-25} {group.Count(),3} chunks");
        }

        Console.WriteLine($"Total: {chunks.Count} chunks. Length (chars): " +
        $"min {chunks.Min(c => c.Text.Length)}, " +
        $"avg {chunks.Average(c => c.Text.Length):F0}, " +
        $"max {chunks.Max(c => c.Text.Length)}");

        // 2. Show two chunks so we can check the quality
        foreach (var chunk in chunks.Take(2))
        {
            Console.WriteLine($"\n[{chunk.Id}] {chunk.Citation}");
            Console.WriteLine(Preview(chunk.Text, 200));
        }

        // 3. Embed
        Console.WriteLine("\n--- Embedding chunks ---");
        var embedded = await ingestor.EmbedAsync(chunks);
        Console.WriteLine($"Done in {stopwatch.Elapsed.TotalSeconds:F1} s");

        // 4. Search across all manuals (brute force, like Step 2)
        Console.WriteLine("\n--- Search all manuals ('back' to return) ---");
        while (true)
        {
            Console.Write("\nSearch: ");
            var query = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(query) ||
            query.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            var queryVector = await generator.GenerateVectorAsync(query);
            var top = embedded
            .Select(e => new
            {
                e.Chunk,
                Score = TensorPrimitives.CosineSimilarity(
                queryVector.Span, e.Vector.Span)
            })
            .OrderByDescending(r => r.Score)
            .Take(3);
            foreach (var r in top)
            {
                Console.WriteLine($"\n{r.Score:F3} {r.Chunk.Citation}");
                Console.WriteLine($" {Preview(r.Chunk.Text, 150)}");
            }
        }
    }

    private static string Preview(string text, int length)
    {
        var oneLine = text.Replace("\r", " ").Replace("\n", " ");
        return oneLine.Length <= length ? oneLine : oneLine[..length] + "...";
    }
}