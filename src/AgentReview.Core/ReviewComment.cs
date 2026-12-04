namespace AgentReview.Core;

/// <summary>
/// How serious a review finding is.
/// </summary>
public enum ReviewSeverity
{
    Info,
    Warning,
    Error
}

/// <summary>
/// One structured finding from a review.
/// </summary>
public sealed record ReviewComment(
    ReviewSeverity Severity,
    string File,
    int Line,
    string Rule,
    string Suggestion);
