using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

namespace ManualAssistant.Cli;

public static class EmbeddingDemo
{
    // A tiny "manual": six sentences from different products.
    private static readonly string[] ManualSentences =
    [
        "To reset the router, press and hold the reset button for 10 seconds.",
        "If the Wi-Fi light blinks red, restart the modem and check the cable.",
        "Clean the washing machine drum once a month using the self-clean program.",
        "Charge the vacuum cleaner battery fully before first use.",
        "Do not use bleach or abrasive cleaners on the stainless steel surface.",
        "The warranty covers manufacturing defects for two years from purchase."
    ];

    public static async Task RunAsync(
        IEmbeddingGenerator<string, Embedding<float>> generator)
    {
        // Part A: look inside one embedding
        Console.WriteLine("\n--- Part A: what does an embedding look like? ---");

        ReadOnlyMemory<float> sample = await generator.GenerateVectorAsync("How do I reset my router?");

        Console.WriteLine($"Dimensions: {sample.Length}");
        Console.WriteLine("First 8 values: " + string.Join(", ", sample.ToArray().Take(8).Select(v => v.ToString("F4"))));

        // Part B: embed all manual sentences in ONE call (batch)
        Console.WriteLine("\n--- Part B: embedding the manual sentences ---");

        GeneratedEmbeddings<Embedding<float>> sentenceEmbeddings = await generator.GenerateAsync(ManualSentences);

        Console.WriteLine($"Created {sentenceEmbeddings.Count} embeddings.");

        // Part C: semantic search loop
        Console.WriteLine("\n--- Part C: semantic search ---");
        Console.WriteLine("Type a question, or 'back' to return to the menu.");

        while (true)
        {
            Console.Write("\nSearch: ");
            var query = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(query) || query.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            } 

            ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query);

            var results = ManualSentences.Select((sentence, index) => new
            {
                Sentence = sentence,
                Score = TensorPrimitives.CosineSimilarity(
                    queryVector.Span,
                    sentenceEmbeddings[index].Vector.Span)
            })
            .OrderByDescending(r => r.Score);

            foreach (var r in results)
            {
                var bar = new string('#', (int)(Math.Max(r.Score, 0) * 20));
                Console.WriteLine($"{r.Score:F3} {bar,-20} {r.Sentence}");
            }
        }


    }
}