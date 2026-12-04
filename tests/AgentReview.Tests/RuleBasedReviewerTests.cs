using AgentReview.Core;

namespace AgentReview.Tests;

public sealed class RuleBasedReviewerTests
{
    private static PullRequestDiff DiffWith(params (string Path, DiffLine[] Lines)[] files)
    {
        return new PullRequestDiff(files.Select(f => new DiffFile(f.Path, f.Lines)).ToList());
    }

    private static DiffLine Line(int number, string content) => new(number, content);

    [Fact]
    public void FlagsTodoComments()
    {
        var diff = DiffWith(("a.cs", new[] { Line(3, "// TODO: fix this later") }));
        var comments = new RuleBasedReviewer().Review(diff);

        var comment = Assert.Single(comments);
        Assert.Equal(ReviewSeverity.Warning, comment.Severity);
        Assert.Equal("todo-comment", comment.Rule);
        Assert.Equal(3, comment.Line);
    }

    [Fact]
    public void FlagsFixmeComments()
    {
        var diff = DiffWith(("a.cs", new[] { Line(7, "// FIXME: this is a hack") }));
        var comments = new RuleBasedReviewer().Review(diff);

        Assert.Single(comments);
    }

    [Fact]
    public void FlagsLinesOver120Characters()
    {
        var longLine = new string('x', 121);
        var diff = DiffWith(("a.cs", new[] { Line(1, longLine) }));
        var comments = new RuleBasedReviewer().Review(diff);

        var comment = Assert.Single(comments);
        Assert.Equal("long-line", comment.Rule);
        Assert.Equal(ReviewSeverity.Info, comment.Severity);
    }

    [Fact]
    public void LineOfExactly120CharactersIsFine()
    {
        var line = new string('x', 120);
        var diff = DiffWith(("a.cs", new[] { Line(1, line) }));
        var comments = new RuleBasedReviewer().Review(diff);

        Assert.Empty(comments);
    }

    [Fact]
    public void FlagsEmptyCatchBlock()
    {
        var diff = DiffWith(("a.cs", new[]
        {
            Line(10, "catch (Exception)"),
            Line(11, "{"),
            Line(12, "}"),
        }));

        var comments = new RuleBasedReviewer().Review(diff);

        var comment = Assert.Single(comments);
        Assert.Equal("empty-catch", comment.Rule);
        Assert.Equal(ReviewSeverity.Error, comment.Severity);
        Assert.Equal(10, comment.Line);
    }

    [Fact]
    public void FlagsSameLineEmptyCatchBlock()
    {
        var diff = DiffWith(("a.cs", new[] { Line(10, "catch (Exception) { }") }));
        var comments = new RuleBasedReviewer().Review(diff);

        var comment = Assert.Single(comments);
        Assert.Equal("empty-catch", comment.Rule);
    }

    [Fact]
    public void CatchBlockWithHandlingIsFine()
    {
        var diff = DiffWith(("a.cs", new[]
        {
            Line(10, "catch (Exception ex)"),
            Line(11, "{"),
            Line(12, "    _logger.LogError(ex, \"failed\");"),
            Line(13, "}"),
        }));

        var comments = new RuleBasedReviewer().Review(diff);

        Assert.Empty(comments);
    }

    [Fact]
    public void CleanDiffProducesNoComments()
    {
        var diff = DiffWith(("a.cs", new[]
        {
            Line(1, "public void Save(Order order)"),
            Line(2, "{"),
            Line(3, "    _store.Save(order);"),
            Line(4, "}"),
        }));

        var comments = new RuleBasedReviewer().Review(diff);

        Assert.Empty(comments);
    }
}
