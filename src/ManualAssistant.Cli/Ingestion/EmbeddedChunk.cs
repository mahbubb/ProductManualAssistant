namespace ManualAssistant.Cli.Ingestion;

// A chunk together with its embedding vector.
public sealed record EmbeddedChunk(ManualChunk Chunk, ReadOnlyMemory<float> Vector);