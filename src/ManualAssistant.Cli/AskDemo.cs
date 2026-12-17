using ManualAssistant.Cli.Ingestion;
using ManualAssistant.Cli.Rag;
using ManualAssistant.Cli.Search;
namespace ManualAssistant.Cli;
public static class AskDemo
{
    public static async Task RunAsync(
        ManualIngestor ingestor,
        ManualSearchService searchService,
        ManualAssistantService assistant,
        string manualsFolder
    )
    {
        // Index only once per run (option 4 may have done it already).
        if (!searchService.HasData)
        {
            var folder = Path.GetFullPath(manualsFolder);
            if (!Directory.Exists(folder))
            {
                Console.WriteLine($"Folder not found: {folder}");
                return;
            }
            Console.WriteLine("\n--- Indexing manuals (first time in this run) ---");
            var chunks = ingestor.LoadAndChunk(folder);
            var embedded = await ingestor.EmbedAsync(chunks);
            await searchService.IndexAsync(embedded);
        }

        var products = searchService.Products;
        Console.WriteLine($"\nProducts: {string.Join(", ", products)}");
        Console.WriteLine("Ask a question. Commands: 'use <product>', 'use all', 'back'.");
        string? product = null;

        while (true)
        {
            Console.Write($"\n[{product ?? "all products"}] You: ");
            
            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input) ||
            input.Equals("back", StringComparison.OrdinalIgnoreCase))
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

            // 1. Retrieve
            var sources = await assistant.FindSourcesAsync(input, product);

            // 2 + 3. Augment and generate (streamed)
            Console.Write("AI: ");

            await foreach (var text in assistant.StreamAnswerAsync(input, sources))
            {
                Console.Write(text);
            }

            Console.WriteLine();

            // 4. Citations
            if (sources.Count == 0)
            {
                Console.WriteLine("(No manual section scored above the minimum score.)");
                continue;
            }

            Console.WriteLine("\nSources:");

            for (var i = 0; i < sources.Count; i++)
            {
                var hit = sources[i];
                Console.WriteLine(
                $" [{i + 1}] {hit.Record.Citation} (score {hit.Score:F3})");
            }
        }
    }
}    