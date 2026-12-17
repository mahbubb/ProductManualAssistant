namespace ManualAssistant.Cli.Search;
// One search result: the matching chunk and how similar it is to the question.
public sealed record SearchHit(ManualChunkRecord Record, double Score);