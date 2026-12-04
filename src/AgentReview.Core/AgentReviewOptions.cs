namespace AgentReview.Core;

/// <summary>
/// Settings read from appsettings.json. Only the model name lives
/// here. The API key is never stored in config or code; it comes
/// from the OPENAI_API_KEY environment variable.
/// </summary>
public sealed class AgentReviewOptions
{
    public string OpenAiModel { get; set; } = "gpt-4o-mini";
}
