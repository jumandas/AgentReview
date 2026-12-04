namespace AgentReview.Core;

/// <summary>
/// The Day 1 reviewer. Simple, honest rules over added lines only:
/// TODO and FIXME comments, lines over 120 characters, and empty
/// catch blocks. No language model is called.
/// </summary>
public sealed class RuleBasedReviewer : IReviewer
{
    public string Name => "RuleBased";

    private const int MaxLineLength = 120;

    public IReadOnlyList<ReviewComment> Review(PullRequestDiff diff)
    {
        var comments = new List<ReviewComment>();

        foreach (var file in diff.Files)
        {
            comments.AddRange(FindTodoComments(file));
            comments.AddRange(FindLongLines(file));
            comments.AddRange(FindEmptyCatchBlocks(file));
        }

        return comments
            .OrderBy(c => c.File, StringComparer.Ordinal)
            .ThenBy(c => c.Line)
            .ToList();
    }

    private static IEnumerable<ReviewComment> FindTodoComments(DiffFile file)
    {
        foreach (var line in file.AddedLines)
        {
            if (line.Content.Contains("TODO", StringComparison.Ordinal)
                || line.Content.Contains("FIXME", StringComparison.Ordinal))
            {
                yield return new ReviewComment(
                    ReviewSeverity.Warning,
                    file.Path,
                    line.LineNumber,
                    "todo-comment",
                    "This TODO or FIXME is landing in the pull request. Resolve it here or file a follow up task so it is not lost.");
            }
        }
    }

    private static IEnumerable<ReviewComment> FindLongLines(DiffFile file)
    {
        foreach (var line in file.AddedLines)
        {
            if (line.Content.Length > MaxLineLength)
            {
                yield return new ReviewComment(
                    ReviewSeverity.Info,
                    file.Path,
                    line.LineNumber,
                    "long-line",
                    $"This line is {line.Content.Length} characters, over the {MaxLineLength} limit. Split it so the diff stays readable.");
            }
        }
    }

    private static IEnumerable<ReviewComment> FindEmptyCatchBlocks(DiffFile file)
    {
        var lines = file.AddedLines;
        for (var i = 0; i < lines.Count; i++)
        {
            var trimmed = lines[i].Content.Trim();
            if (!IsCatchLine(trimmed))
            {
                continue;
            }

            // Same line empty block: catch (Exception) { }
            var open = trimmed.IndexOf('{');
            var close = trimmed.IndexOf('}');
            if (open >= 0 && close > open && string.IsNullOrWhiteSpace(trimmed[(open + 1)..close]))
            {
                yield return EmptyCatchComment(file, lines[i].LineNumber);
                continue;
            }

            // Multi line empty block: a catch line, then "{", then "}".
            if (i + 2 < lines.Count
                && lines[i + 1].Content.Trim() == "{"
                && lines[i + 2].Content.Trim() == "}")
            {
                yield return EmptyCatchComment(file, lines[i].LineNumber);
            }
        }
    }

    private static bool IsCatchLine(string trimmed)
    {
        return trimmed == "catch"
            || trimmed.StartsWith("catch (", StringComparison.Ordinal)
            || trimmed.StartsWith("catch{", StringComparison.Ordinal)
            || trimmed.StartsWith("catch {", StringComparison.Ordinal);
    }

    private static ReviewComment EmptyCatchComment(DiffFile file, int lineNumber)
    {
        return new ReviewComment(
            ReviewSeverity.Error,
            file.Path,
            lineNumber,
            "empty-catch",
            "This catch block is empty, so errors are swallowed silently. Log the exception or handle it, and add a comment if swallowing is intentional.");
    }
}
