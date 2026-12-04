namespace AgentReview.Core;

/// <summary>
/// Parses the simple Day 1 diff format into a PullRequestDiff.
/// Format: a line "File: path" starts a file section, then lines
/// "number: content" list the added lines with their line numbers.
/// Lines starting with "#" and blank lines are ignored.
/// Day 2 will add full unified diff parsing.
/// </summary>
public static class DiffParser
{
    public static PullRequestDiff Parse(string text)
    {
        var files = new List<DiffFile>();
        string? currentPath = null;
        var currentLines = new List<DiffLine>();

        foreach (var rawLine in text.Split('\n'))
        {
            var line = rawLine.TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith("File:", StringComparison.Ordinal))
            {
                if (currentPath is not null)
                {
                    files.Add(new DiffFile(currentPath, currentLines));
                    currentLines = new List<DiffLine>();
                }

                currentPath = line["File:".Length..].Trim();
                continue;
            }

            var colon = line.IndexOf(':');
            if (colon > 0
                && currentPath is not null
                && int.TryParse(line[..colon].Trim(), out var lineNumber))
            {
                var content = line[(colon + 1)..];
                if (content.StartsWith(' '))
                {
                    content = content[1..];
                }

                currentLines.Add(new DiffLine(lineNumber, content));
            }
        }

        if (currentPath is not null)
        {
            files.Add(new DiffFile(currentPath, currentLines));
        }

        return new PullRequestDiff(files);
    }
}
