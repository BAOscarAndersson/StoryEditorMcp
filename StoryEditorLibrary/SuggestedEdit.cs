using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace StoryEditorLibrary;

public record SuggestedEdit(
    ChapterId ChapterId,
    string Original,
    string Edit,
    string Reason,
    string? Accepted = "",
    int? StartIndex = null)
{
    const string accepted = "y";
    const string rejected = "n";

    public string AsHtmlComment()
    {
        string? json = JsonSerializer.Serialize(this);

        return $"""
                <!-- 
                {json}
                -->
                """;
    }

    public static SuggestedEdit? FromHtmlComment(ChapterId id, string htmlComment)
    {
        try
        {
            ReadOnlySpan<char> json = htmlComment
                .AsSpan()
                [4..^3];

            SuggestedEdit? t = JsonSerializer.Deserialize<SuggestedEdit>(json);

            if (t is SuggestedEdit se)
                return se with { ChapterId = id };
            else
                return null;
        }
        catch
        {
            return null;
        }
    }

    internal bool ApprovedOrRejected()
    {
        return Accepted is accepted or rejected;
    }

    internal bool Approved()
    {
        return Accepted is accepted;
    }

    internal bool Rejected()
    {
        return Accepted is rejected;
    }

    internal int? EndIndex()
    {
        if (StartIndex is null)
            return null;

        return StartIndex + Original.Length;
    }
}

internal partial class SuggestedEditRegex
{

    [GeneratedRegex("<!--(.*?)-->", RegexOptions.IgnoreCase | RegexOptions.Singleline, "en-SE")]
    public static partial Regex HtmlCommentRegex { get; }
}