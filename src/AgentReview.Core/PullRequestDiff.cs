namespace AgentReview.Core;

/// <summary>
/// One added line in a diff, with its line number in the new file.
/// </summary>
public sealed record DiffLine(int LineNumber, string Content);

/// <summary>
/// One changed file in a diff, with its added lines.
/// </summary>
public sealed record DiffFile(string Path, IReadOnlyList<DiffLine> AddedLines);

/// <summary>
/// A pull request diff: the set of files it touches.
/// </summary>
public sealed record PullRequestDiff(IReadOnlyList<DiffFile> Files);
