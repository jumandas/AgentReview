namespace AgentReview.Core;

/// <summary>
/// The agent loop: observe, plan, act, reflect.
/// Day 1 works from a local diff file. Day 2 adds real pull request
/// sources, Day 3 adds an LLM reviewer behind IReviewer.
/// </summary>
public sealed class ReviewAgent
{
    private readonly IReadOnlyList<IReviewer> _reviewers;

    public ReviewAgent(IEnumerable<IReviewer> reviewers)
    {
        _reviewers = reviewers.ToList();
    }

    /// <summary>
    /// Runs one full review over diff text and returns the result.
    /// </summary>
    public ReviewResult Review(string diffText)
    {
        // Observe: read the diff and see what changed.
        var diff = DiffParser.Parse(diffText);
        var addedLines = diff.Files.Sum(f => f.AddedLines.Count);

        // Plan: decide which checks to run for this diff.
        var plan = Plan(diff);

        // Act: run the planned checks and collect findings.
        var comments = new List<ReviewComment>();
        foreach (var reviewer in plan)
        {
            comments.AddRange(reviewer.Review(diff));
        }

        comments = comments
            .OrderBy(c => c.File, StringComparer.Ordinal)
            .ThenBy(c => c.Line)
            .ToList();

        // Reflect: summarise what the agent did and why.
        var summary = Reflect(diff, addedLines, plan, comments);

        return new ReviewResult(comments, summary);
    }

    private IReadOnlyList<IReviewer> Plan(PullRequestDiff diff)
    {
        if (diff.Files.Count == 0)
        {
            return Array.Empty<IReviewer>();
        }

        return _reviewers;
    }

    private static ReviewSummary Reflect(
        PullRequestDiff diff,
        int addedLines,
        IReadOnlyList<IReviewer> plan,
        IReadOnlyList<ReviewComment> comments)
    {
        var checksRun = plan.Select(r => r.Name).ToList();

        var note = diff.Files.Count == 0
            ? "The diff was empty, so no checks ran."
            : $"Ran {string.Join(", ", checksRun)} over {Count(diff.Files.Count, "file", "files")} and {Count(addedLines, "added line", "added lines")}. Only rule based checks ran because the LLM reviewer arrives on Day 3.";

        return new ReviewSummary(
            diff.Files.Count,
            addedLines,
            comments.Count,
            checksRun,
            note);
    }

    private static string Count(int count, string singular, string plural)
    {
        return count == 1 ? $"1 {singular}" : $"{count} {plural}";
    }
}
