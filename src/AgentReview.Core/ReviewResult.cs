namespace AgentReview.Core;

/// <summary>
/// Short summary of a review run, written by the reflect step.
/// </summary>
public sealed record ReviewSummary(
    int FilesReviewed,
    int AddedLinesReviewed,
    int CommentsFound,
    IReadOnlyList<string> ChecksRun,
    string Notes);

/// <summary>
/// The full result of one agent review run.
/// </summary>
public sealed record ReviewResult(
    IReadOnlyList<ReviewComment> Comments,
    ReviewSummary Summary);
