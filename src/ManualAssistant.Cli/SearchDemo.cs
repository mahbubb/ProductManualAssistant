using ManualAssistant.Cli.Ingestion;
using ManualAssistant.Cli.Search;
namespace ManualAssistant.Cli;
public static class SearchDemo
{
    public static async Task RunAsync(ManualIngestor ingestor, ManualSearchService searchService, string manualsFolder)
    {
        var folder = Path.GetFullPath(manualsFolder);
        
        if (!Directory.Exists(folder))
        {
            Console.WriteLine($"Folder not found: {folder}");
            return;
        }

        // 1. Ingest (Step 3 pipeline) and index into the vector store
        Console.WriteLine("\n--- Indexing manuals into the vector store ---");

        var chunks = ingestor.LoadAndChunk(folder);

        var embedded = await ingestor.EmbedAsync(chunks);

        await searchService.IndexAsync(embedded);

        var products = chunks
        .Select(c => Path.GetFileNameWithoutExtension(c.Source))
        .Distinct()
        .Order()
        .ToList();

        Console.WriteLine($"Indexed {embedded.Count} chunks.");

        Console.WriteLine($"Products: {string.Join(", ", products)}");

        // 2. Search loop with an optional product filter
        Console.WriteLine("\nCommands: 'use <product>' to filter, " + "'use all' to clear, 'back' to return.");

        string? product = null;

        while (true)
        {
            Console.Write($"\n[{product ?? "all products"}] Search: ");
            
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) || input.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (input.StartsWith("use ", StringComparison.OrdinalIgnoreCase))
            {
                var name = input[4..].Trim();

                if (name.Equals("all", StringComparison.OrdinalIgnoreCase))
                {
                    product = null;
                }
                else if (products.Contains(name))
                {
                    product = name;
                }
                else
                {
                    Console.WriteLine(
                    $"Unknown product. Choose: {string.Join(", ", products)}");
                }

                continue;
            }

            var hits = await searchService.SearchAsync(input, top: 3, product);
            foreach (var hit in hits)
            {
                Console.WriteLine($"\n{hit.Score:F3} {hit.Record.Citation}");
                Console.WriteLine($" {Preview(hit.Record.Text, 150)}");
            }
        }
    }
    
    private static string Preview(string text, int length)
    {
        var oneLine = text.Replace("\r", " ").Replace("\n", " ");
        return oneLine.Length <= length ? oneLine : oneLine[..length] + "...";
    }
}