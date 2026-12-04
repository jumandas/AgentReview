namespace AgentReview.Core;

/// <summary>
/// A single review check. Day 3 adds an LLM reviewer behind this
/// same interface, so the agent loop does not need to change.
/// </summary>
public interface IReviewer
{
    /// <summary>The short name shown in the plan and summary.</summary>
    string Name { get; }

    /// <summary>Runs this check over the diff and returns its findings.</summary>
    IReadOnlyList<ReviewComment> Review(PullRequestDiff diff);
}
