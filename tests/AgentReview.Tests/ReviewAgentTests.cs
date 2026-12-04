using AgentReview.Core;

namespace AgentReview.Tests;

public sealed class ReviewAgentTests
{
    private const string SampleDiff = """
        File: src/Orders/OrderService.cs
        14:     // TODO: validate the order total before charging
        22:     var confirmationMessage = "Your order has been placed.";
        """;

    [Fact]
    public void ReviewRunsObservePlanActReflect()
    {
        var agent = new ReviewAgent(new IReviewer[] { new RuleBasedReviewer() });
        var result = agent.Review(SampleDiff);

        Assert.Single(result.Comments);
        Assert.Equal("todo-comment", result.Comments[0].Rule);
        Assert.Equal(1, result.Summary.FilesReviewed);
        Assert.Equal(2, result.Summary.AddedLinesReviewed);
        Assert.Equal(1, result.Summary.CommentsFound);
        Assert.Contains("RuleBased", result.Summary.ChecksRun);
        Assert.False(string.IsNullOrWhiteSpace(result.Summary.Notes));
    }

    [Fact]
    public void ReviewOfEmptyDiffRunsNoChecks()
    {
        var agent = new ReviewAgent(new IReviewer[] { new RuleBasedReviewer() });
        var result = agent.Review(string.Empty);

        Assert.Empty(result.Comments);
        Assert.Equal(0, result.Summary.FilesReviewed);
        Assert.Empty(result.Summary.ChecksRun);
    }
}
