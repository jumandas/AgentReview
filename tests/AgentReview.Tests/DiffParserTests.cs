using AgentReview.Core;

namespace AgentReview.Tests;

public sealed class DiffParserTests
{
    private const string SampleDiff = """
        # Sample diff
        File: src/Orders/OrderService.cs
        12: public void Process(Order order)
        13: {
        14:     // TODO: validate the order
        File: src/Orders/Order.cs
        5: public sealed record Order(int Id);
        """;

    [Fact]
    public void ParseGroupsLinesByFile()
    {
        var diff = DiffParser.Parse(SampleDiff);

        Assert.Equal(2, diff.Files.Count);
        Assert.Equal("src/Orders/OrderService.cs", diff.Files[0].Path);
        Assert.Equal(3, diff.Files[0].AddedLines.Count);
        Assert.Equal("src/Orders/Order.cs", diff.Files[1].Path);
        Assert.Single(diff.Files[1].AddedLines);
    }

    [Fact]
    public void ParseKeepsLineNumbersAndContent()
    {
        var diff = DiffParser.Parse(SampleDiff);

        var line = diff.Files[0].AddedLines[2];
        Assert.Equal(14, line.LineNumber);
        Assert.Contains("TODO", line.Content);
    }

    [Fact]
    public void ParseEmptyTextReturnsNoFiles()
    {
        var diff = DiffParser.Parse(string.Empty);

        Assert.Empty(diff.Files);
    }

    [Fact]
    public void ParseIgnoresCommentsAndBlankLines()
    {
        var diff = DiffParser.Parse("# just a comment\n\nFile: a.cs\n1: x\n");

        Assert.Single(diff.Files);
        Assert.Single(diff.Files[0].AddedLines);
    }
}
