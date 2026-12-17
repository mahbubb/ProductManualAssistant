using ManualAssistant.Cli.Search;
using Microsoft.Extensions.AI;
namespace ManualAssistant.Cli.Rag;
public sealed class ManualAssistantService(
    ManualSearchService searchService,
    IChatClient chatClient,
    double minScore = 0.50,
    int top = 4
)
{
    // 1. RETRIEVE: search, then keep only good enough matches.
    public async Task<IReadOnlyList<SearchHit>> FindSourcesAsync(
    string question, string? product = null)
    {
        var hits = await searchService.SearchAsync(question, top, product);
        return hits.Where(h => h.Score >= minScore).ToList();
    }
    
    // 2 + 3. AUGMENT and GENERATE: build the prompt and stream the answer.
    public async IAsyncEnumerable<string> StreamAnswerAsync(
    string question, IReadOnlyList<SearchHit> sources)
    {
        // Nothing relevant found: answer without calling the model.
        if (sources.Count == 0)
        {
            yield return PromptBuilder.NotFoundAnswer;
            yield break;
        }

        List<ChatMessage> messages =
        [
        new(ChatRole.System, PromptBuilder.SystemPrompt),
        new(ChatRole.User, PromptBuilder.BuildUserMessage(question, sources))
        ];

        var options = new ChatOptions { Temperature = 0.1f };
        await foreach (var update in
        chatClient.GetStreamingResponseAsync(messages, options))
        {
            if (!string.IsNullOrEmpty(update.Text))
            {
                yield return update.Text;
            }
        }
    }
}