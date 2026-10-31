namespace Bureau.Common.Help;

/// <summary>One part of a topic's text: a paragraph, a group heading, or a shortcut row.</summary>
internal abstract record HelpBlock;

internal sealed record HelpParagraph(string Text) : HelpBlock;

internal sealed record HelpTableHeading(string Text) : HelpBlock;

internal sealed record HelpShortcutRow(string Keys, string Action) : HelpBlock;

// A topic body is plain text from resw. A line holding " | " is a shortcut row, keys before it and
// the action after ("Ctrl+A | Select all slides"). The text line directly above a run of rows, with
// no blank line between, is that group's heading. Everything else is prose: blank lines separate
// paragraphs and single line breaks are kept. The separator needs its spaces so that prose with a
// bare "|" stays prose.
internal static class HelpBody
{
    private const string RowSeparator = " | ";

    public static IReadOnlyList<HelpBlock> Parse(string body)
    {
        var blocks = new List<HelpBlock>();
        var pendingLines = new List<string>();

        void FlushParagraph()
        {
            if (pendingLines.Count > 0)
            {
                blocks.Add(new HelpParagraph(string.Join("\n", pendingLines)));
                pendingLines.Clear();
            }
        }

        foreach (string rawLine in body.ReplaceLineEndings("\n").Split('\n'))
        {
            string line = rawLine.Trim();
            int separator = line.IndexOf(RowSeparator, StringComparison.Ordinal);
            if (separator > 0)
            {
                if (pendingLines.Count > 0)
                {
                    // Only the last line above the rows is the heading; anything before it is prose.
                    string heading = pendingLines[^1];
                    pendingLines.RemoveAt(pendingLines.Count - 1);
                    FlushParagraph();
                    blocks.Add(new HelpTableHeading(heading));
                }

                blocks.Add(new HelpShortcutRow(
                    line[..separator].Trim(),
                    line[(separator + RowSeparator.Length)..].Trim()));
            }
            else if (line.Length == 0)
            {
                FlushParagraph();
            }
            else
            {
                pendingLines.Add(line);
            }
        }

        FlushParagraph();
        return blocks;
    }
}
