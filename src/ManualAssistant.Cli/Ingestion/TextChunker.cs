using System.Text;
using System.Text.RegularExpressions;

namespace ManualAssistant.Cli.Ingestion;
public sealed class TextChunker(int maxChars = 1000, int overlapChars = 200)
{
    public IEnumerable<string> Split(string text)
    {
        // Use one kind of line break, then split into paragraphs
        // (a blank line means a new paragraph).
        var paragraphs = text
        .Replace("\r\n", "\n")
        .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var current = new StringBuilder();
        foreach (var paragraph in paragraphs)
        {
            foreach (var piece in SplitLongParagraph(paragraph))
            {
                // The next piece does not fit: close this chunk and start a new one.
                if (current.Length > 0 && current.Length + piece.Length + 2 > maxChars)
                {
                    var chunk = current.ToString();
                    yield return chunk;
                    current.Clear();
                    current.Append(TakeOverlap(chunk));
                }

                if (current.Length > 0)
                {
                    current.Append("\n\n");
                }

                current.Append(piece);
            }
        }

        if (current.Length > 0)
        {
            yield return current.ToString();
        }
    }

    // A paragraph longer than maxChars is split into sentences.
    private IEnumerable<string> SplitLongParagraph(string paragraph)
    {
        if (paragraph.Length <= maxChars)
        {
            yield return paragraph;
            yield break;
        }

        var sentences = Regex.Split(paragraph, @"(?<=[.!?])\s+");
        var current = new StringBuilder();

        foreach (var sentence in sentences)
        {
            if (current.Length > 0 && current.Length + sentence.Length + 1 > maxChars)
            {
                yield return current.ToString();
                current.Clear();
            }
        
            // Very rare: one sentence longer than maxChars. Cut it by characters.
            if (sentence.Length > maxChars)
            {
                for (var i = 0; i < sentence.Length; i += maxChars)
                {
                    var length = Math.Min(maxChars, sentence.Length - i);
                    yield return sentence.Substring(i, length);
                }
                continue;
            }

            if (current.Length > 0)
            {
                current.Append(' ');
            }
            
            current.Append(sentence);
        }

        if (current.Length > 0)
        {
            yield return current.ToString();
        }
    }

    // The last ~overlapChars characters of a chunk, starting at a whole word.
    private string TakeOverlap(string chunk)
    {
        if (overlapChars <= 0 || chunk.Length <= overlapChars)
        {
            return string.Empty;
        }
        var start = chunk.Length - overlapChars;
        var space = chunk.IndexOf(' ', start);
        return space < 0 ? string.Empty : chunk[(space + 1)..];
    }
}