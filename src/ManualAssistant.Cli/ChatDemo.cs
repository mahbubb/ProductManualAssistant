using System.Text;
using Microsoft.Extensions.AI;

namespace ManualAssistant.Cli;

public static class ChatDemo
{
    public static async Task RunAsync(IChatClient chatClient, string modelName)
    {
        List<ChatMessage> history = 
        [
            new(ChatRole.System, "You are a helpful assistant that answers questions " + 
            "about product manuals. Keep answers short and clear. " +
            "If you don't know, say you don't know.")
        ];

        Console.WriteLine($"\n--- Chat (model: {modelName}) ---");
        Console.WriteLine("Type your question, or 'back' to return to the menu.");

        while (true)
        {
            Console.Write("\nYou: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) || input.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            history.Add(new ChatMessage(ChatRole.User, input));

            Console.Write("AI: ");
            var answer = new StringBuilder();

            await foreach (var update in chatClient.GetStreamingResponseAsync(history))
            {
                Console.Write(update.Text);
                answer.Append(update.Text);
            }

            Console.WriteLine();
            history.Add(new ChatMessage(ChatRole.Assistant, answer.ToString()));
        }
    }
}