using System.Text;
using ManualAssistant.Cli.Search;
namespace ManualAssistant.Cli.Rag;
public static class PromptBuilder
{
    public const string NotFoundAnswer = "I could not find this in the manuals.";
    // The rules. Sent as the system message.
    public static readonly string SystemPrompt = $"""
    You are the Product Manual Assistant. You answer questions about home
    products using ONLY the numbered sources you are given.
    Rules:
    1. Use only facts that appear in the sources. Never use your own knowledge.
    2. After each fact, write the number of its source in square brackets, like [1].
    3. Ignore sources that do not help to answer the question.
    4. If the sources do not contain the answer, reply exactly: "{NotFoundAnswer}"
    5. If the sources are about different products and the question does not
    name a product, answer separately for each product and name it.
    6. Keep the answer short: at most 5 sentences, or a short numbered list of steps.
    """;
    // The data and the question. Sent as the user message.
    public static string BuildUserMessage(string question, IReadOnlyList<SearchHit> sources)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Sources:");
        for (var i = 0; i < sources.Count; i++)
        {
            var record = sources[i].Record;
            builder.AppendLine();
            builder.AppendLine($"[{i + 1}] ({record.Citation})");
            builder.AppendLine(record.Text);
        }
        builder.AppendLine();
        builder.AppendLine($"Question: {question}");
        return builder.ToString();
    }
}