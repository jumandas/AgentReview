using System.Text.Json;
using AgentReview.Core;

var diffPath = args.Length > 0 ? args[0] : "samples/sample-pr.diff";
var options = LoadOptions();

if (!File.Exists(diffPath))
{
    Console.WriteLine($"Diff file not found: {diffPath}");
    Console.WriteLine("Usage: AgentReview.Cli [path to diff file]");
    Console.WriteLine("Default: samples/sample-pr.diff");
    return 1;
}

var diffText = File.ReadAllText(diffPath);
var agent = new ReviewAgent(new IReviewer[] { new RuleBasedReviewer() });
var result = agent.Review(diffText);

Console.WriteLine($"AgentReview: reviewed {result.Summary.FilesReviewed} file(s), {result.Summary.AddedLinesReviewed} added line(s).");
Console.WriteLine($"Configured OpenAI model: {options.OpenAiModel} (not called yet, the LLM reviewer arrives on Day 3).");
Console.WriteLine();

if (result.Comments.Count == 0)
{
    Console.WriteLine("No findings. The diff looks clean to the rule based checks.");
}
else
{
    foreach (var comment in result.Comments)
    {
        Console.WriteLine($"[{comment.Severity}] {comment.File}:{comment.Line} ({comment.Rule})");
        Console.WriteLine($"  {comment.Suggestion}");
    }
}

Console.WriteLine();
Console.WriteLine($"Summary: {result.Summary.Notes}");

return 0;

static AgentReviewOptions LoadOptions()
{
    var candidates = new[]
    {
        Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
        Path.Combine(Directory.GetCurrentDirectory(), "src", "AgentReview.Cli", "appsettings.json"),
        Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
    };

    foreach (var path in candidates)
    {
        if (File.Exists(path))
        {
            return ReadOptions(path);
        }
    }

    return new AgentReviewOptions();
}

static AgentReviewOptions ReadOptions(string path)
{
    try
    {
        var json = File.ReadAllText(path);
        var options = new AgentReviewOptions();

        using var document = JsonDocument.Parse(json);
        if (document.RootElement.TryGetProperty("OpenAI", out var openAi)
            && openAi.TryGetProperty("Model", out var model)
            && model.ValueKind == JsonValueKind.String
            && model.GetString() is { Length: > 0 } modelName)
        {
            options.OpenAiModel = modelName;
        }

        return options;
    }
    catch (JsonException)
    {
        Console.WriteLine("Warning: appsettings.json could not be read, using defaults.");
        return new AgentReviewOptions();
    }
}
