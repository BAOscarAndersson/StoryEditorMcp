using System.Threading.Channels;

namespace StoryEditorMcp;

public class AgentCaller : BackgroundService
{
    readonly IHttpClientFactory factory;
    private readonly WorkRegistry workRegistry;
    readonly ChannelReader<WorkItem> agentChannel;
    readonly ILogger<AgentCaller> logger;

    public AgentCaller(
        AgentChannel agentChannel,
        ILogger<AgentCaller> logger,
        IHttpClientFactory factory,
        WorkRegistry workRegistry)
    {
        this.agentChannel = agentChannel.Reader;
        this.logger = logger;
        this.factory = factory;
        this.workRegistry = workRegistry;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        logger.LogInformation("AgentCaller started. Waiting for work...");

        await foreach (WorkItem work in agentChannel.ReadAllAsync(ct))
        {
            try
            {
                int id = work.Id;

                logger.LogInformation("Processing work ID: {id}", id);

                LmStudioResponseOrError result = await CallLlm(work, ct);

                if (result is LmStudioResponse response)
                {
                    string message = string.Join("\n", response.Output
                       .Where(o => o.Type == "message")
                       .Select(o => o.Content ?? ""));

                    workRegistry.Succeded(id, message);
                }
                else if (result is CallError error)
                {
                    workRegistry.Failed(id, error.Reason);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing work {Id}", work.Id);
            }
        }
    }

    async Task<LmStudioResponseOrError> CallLlm(WorkItem work, CancellationToken ct)
    {
        logger.LogInformation("Processing work ID: {Id} for Chapter: {ChapterNr}", work.Id, work.ChapterNr);

        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromMinutes(10));

        var payload = new
        {
            input = Prompt(work),
            model = "google/gemma-4-12b-qat",
            context_length = 42000,
            integrations = new[] { new { type = "plugin", id = "mcp/story-editor" } }
        };

        try
        {
            HttpClient client = factory.CreateClient("AgentApi");

            HttpResponseMessage response = await client.PostAsJsonAsync("api/v1/chat", payload, cts.Token);

            if (!response.IsSuccessStatusCode)
                return new CallError($"Unsuccesful call, code:{response.StatusCode} reason:{response.ReasonPhrase}");

            string json = await response.Content.ReadAsStringAsync(ct);

            LmStudioResponse? t = System.Text.Json.JsonSerializer.Deserialize<LmStudioResponse>(json);

            if (t is null)
                return new CallError("Failed to deserialize LLM response.");
            else
                return t;
        }
        catch (Exception ex)
        {
            return new CallError("Exception when trying to call llm.", ex);
        }
    }

    private static string Prompt(WorkItem work)
    {
        return $"""
            Read chapter {work.ChapterNr} via the tool read_chapter_of_the_story, 
            make suggestions for improved grammar via the tool suggest_an_edit_for_story.
            Please note that you should not suggest any em-dash.
            Please note that text which appears within [] are not to be checked for grammar or errors,
            they are supposed to be incorrect in many places.
            """;
    }
}
