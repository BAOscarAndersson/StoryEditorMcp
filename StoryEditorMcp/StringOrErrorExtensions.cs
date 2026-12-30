using ModelContextProtocol.Protocol;
using StoryEditorLibrary;

namespace StoryEditorMcp;

public static class StringOrErrorExtensions
{
    extension(StringOrError stringOrError)
    {
        public CallToolResult ToCallToolResult()
        {
            return stringOrError switch
            {
                string s => SuccessHandler(s),
                Error e => ErrorHandler(e)
            };
        }
    }

    public static CallToolResult ToCallToolResult(WorkStatusOrResult result)
    {
        return result switch
        {
            StatusInProgress => SuccessHandler("In progress."),
            WorkSucceded s => SuccessHandler(s.Result),
            WorkFailed f => ErrorHandler(new Error(f.error))
        };
    }

    extension(IntOrError intOrError)
    {
        public CallToolResult ToCallToolResult(Func<int, string> successMessage)
        {
            return intOrError switch
            {
                int s => SuccessHandler(successMessage(s)),
                Error e => ErrorHandler(e)
            };
        }
    }

    static CallToolResult SuccessHandler(string content)
    {
        return StringOrErrorToResult(content);
    }

    static CallToolResult ErrorHandler(Error error)
    {
        return StringOrErrorToResult(error.Reason, true);
    }

    static CallToolResult StringOrErrorToResult(string s, bool? isError = false)
    {
        CallToolResult t = new()
        {
            IsError = isError,
        };

        t.Content.Add(new TextContentBlock() { Text = s });

        return t;
    }
}