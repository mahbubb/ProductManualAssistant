using System.Text;
using Microsoft.Extensions.AI;
using OllamaSharp;

// 1. Configuration (we'll move this to appsettings.json in Step 6)
var ollamaEndPoint = new Uri("http://localhost:11434");
const string chatModel = "qwen2.5:3b";

// 2. Create the chat client.
// Stored as IChatClient (the abstraction),
// not OllamaApiClient (the implementation).
IChatClient chatClient = new OllamaApiClient(ollamaEndPoint, chatModel);

// 3. Conversation history. The model has no memory, so we send all messages every time.
List<ChatMessage> history = [
    new(ChatRole.System, "You are a helpful assistant that answers questions about product manuals. " +
"Keep answers short and clear. If you don't know, say you don't know.")
];

Console.WriteLine($"Product Manual Assistant (model: {chatModel})");
Console.WriteLine("Type your question, or 'exit' to quit.");

while (true)
{
    Console.Write("\nYou: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    history.Add(new ChatMessage(ChatRole.User, input));

    // 5. Stream the answer token by token (feels faster on a small PC)
    Console.Write("AI: ");
    var answer = new StringBuilder();

    await foreach (var update in chatClient.GetStreamingResponseAsync(history))
    {
        Console.Write(update.Text);
        answer.Append(update.Text);
    }

    Console.WriteLine();

    // 6. Save the AI's answer so the next question has context
    history.Add(new ChatMessage(ChatRole.Assistant, answer.ToString()));

}