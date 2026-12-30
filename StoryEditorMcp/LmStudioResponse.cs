using System.Text.Json.Serialization;

namespace StoryEditorMcp;

public union LmStudioResponseOrError(LmStudioResponse, CallError);

public record CallError(string Reason, Exception? Ex = null);

public class LmStudioResponse
{
    [JsonPropertyName("model_instance_id")]
    public string ModelInstanceId { get; set; } = string.Empty;

    [JsonPropertyName("output")]
    public List<OutputItem> Output { get; set; } = new();

    [JsonPropertyName("stats")]
    public LlmStats Stats { get; set; } = new();

    [JsonPropertyName("response_id")]
    public string? ResponseId { get; set; }
}

public class OutputItem
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string? Content { get; set; }

    [JsonPropertyName("tool")]
    public string? Tool { get; set; }

    [JsonPropertyName("arguments")]
    public Dictionary<string, object>? Arguments { get; set; }

    [JsonPropertyName("output")]
    public string? Output { get; set; }

    [JsonPropertyName("provider_info")]
    public ProviderInfo? ProviderInfo { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    [JsonPropertyName("tool_name")]
    public string? ToolName { get; set; }
}

public class ProviderInfo
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("plugin_id")]
    public string? PluginId { get; set; }

    [JsonPropertyName("server_label")]
    public string? ServerLabel { get; set; }
}

public class LlmStats
{
    [JsonPropertyName("input_tokens")]
    public int InputTokens { get; set; }

    [JsonPropertyName("total_output_tokens")]
    public int TotalOutputTokens { get; set; }

    [JsonPropertyName("reasoning_output_tokens")]
    public int ReasoningOutputTokens { get; set; }

    [JsonPropertyName("tokens_per_second")]
    public double TokensPerSecond { get; set; }

    [JsonPropertyName("time_to_first_token_seconds")]
    public double TimeToFirstTokenSeconds { get; set; }

    [JsonPropertyName("model_load_time_seconds")]
    public double? ModelLoadTimeSeconds { get; set; }
}