using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using StoryEditorLibrary;
using System.ComponentModel;

namespace StoryEditorMcp.Tools;

public class McpStartLlm
{
    [McpServerTool, Description("" +
        "Starts a check of grammar for a chapter." +
        "This is a longrunning task so only an id for a work item will be return." +
        "Return this id to the user.")]
    public static async Task<CallToolResult> CheckGrammarForChapter(
        AgentChannel channel,
        [Description("Chapter number")] int chapter)
    {
        IntOrError t = channel.CreateEditSuggestionsForChapter(chapter);

        return t.ToCallToolResult(x => $"Work id: {x}");
    }

    [McpServerTool, Description("" +
    "Checks the progress of a grammar check." +
    "The input should be the work id obtained from the tool check_grammar_for_chapter.")]
    public static async Task<CallToolResult> ProgressOfGrammarCheckForChapter(
    WorkRegistry registry,
    [Description("WorkId for a grammar check.")] int workId)
    {
        WorkStatusOrResult t = registry.Status(workId);

        return StringOrErrorExtensions.ToCallToolResult(t);
    }
}