using ManualAssistant.Cli;
using Microsoft.Extensions.AI;
using OllamaSharp;
// Configuration (moves to appsettings.json in Step 6)
var ollamaEndpoint = new Uri("http://localhost:11434");
const string chatModel = "qwen2.5:3b";
const string embeddingModel = "nomic-embed-text";

// Two clients, two abstractions
IChatClient chatClient = new OllamaApiClient(ollamaEndpoint, chatModel);
IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = new OllamaApiClient(ollamaEndpoint, embeddingModel);

// Main menu
while (true)
{
    Console.WriteLine("\n=== Product Manual Assistant ===");
    Console.WriteLine("1. Chat with the AI");
    Console.WriteLine("2. Embeddings demo");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");
    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            await ChatDemo.RunAsync(chatClient, chatModel);
            break;
        case "2":
            await EmbeddingDemo.RunAsync(embeddingGenerator);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Please choose 1, 2 or 0.");
            break;
    }
}