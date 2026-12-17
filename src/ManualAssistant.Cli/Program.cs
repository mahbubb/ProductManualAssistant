using CommunityToolkit.VectorData.InMemory;
using ManualAssistant.Cli;
using ManualAssistant.Cli.Ingestion;
using ManualAssistant.Cli.Rag;
using ManualAssistant.Cli.Search;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using OllamaSharp;
// Configuration (moves to appsettings.json in Step 6)
var ollamaEndpoint = new Uri("http://localhost:11434");
const string chatModel = "qwen2.5:3b";
const string embeddingModel = "nomic-embed-text";
const string manualsFolder = "data/manuals";
// AI clients
IChatClient chatClient = new OllamaApiClient(ollamaEndpoint, chatModel);
IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
new OllamaApiClient(ollamaEndpoint, embeddingModel);
// Ingestion pipeline
var chunker = new TextChunker(maxChars: 1000, overlapChars: 200);
IDocumentLoader[] loaders = [new MarkdownLoader(), new PdfLoader()];
var ingestor = new ManualIngestor(embeddingGenerator, loaders, chunker);
// Vector store and search
VectorStore vectorStore = new InMemoryVectorStore();
var searchService = new ManualSearchService(vectorStore, embeddingGenerator);
// RAG assistant
var assistant = new ManualAssistantService(
searchService, chatClient, minScore: 0.50, top: 4);
// Main menu
while (true)
{
    Console.WriteLine("\n=== Product Manual Assistant ===");
    Console.WriteLine("1. Chat with the AI");
    Console.WriteLine("2. Embeddings demo");
    Console.WriteLine("3. Ingest and search product manuals (Step 3, list)");
    Console.WriteLine("4. Vector store search with product filter (Step 4)");
    Console.WriteLine("5. Ask the manuals - answers with sources (Step 5)");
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
        case "3":
            await IngestionDemo.RunAsync(ingestor, embeddingGenerator, manualsFolder);
            break;
        case "4":
            await SearchDemo.RunAsync(ingestor, searchService, manualsFolder);
            break;
        case "5":
            await AskDemo.RunAsync(ingestor, searchService, assistant, manualsFolder);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Please choose 1-5 or 0.");
            break;
    }
}