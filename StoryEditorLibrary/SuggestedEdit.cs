using System.Text.Json;
using System.Text.RegularExpressions;

namespace StoryEditorLibrary;

public record SuggestedEdit(
    ChapterId ChapterId,
    string Original,
    string Edit,
    string Reason,
    string? Accepted = "u",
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

    public bool IsApprovedOrRejected()
    {
        return Accepted is accepted or rejected;
    }

    internal bool IsApproved()
    {
        return Accepted is accepted;
    }

    internal bool IsRejected()
    {
        return Accepted is rejected;
    }

    internal int? EndIndex()
    {
        if (StartIndex is null)
            return null;

        return StartIndex + Original.Length;
    }

    internal SuggestedEdit Rejected()
    {
        return this with { Accepted = rejected };
    }

    internal SuggestedEdit Approved()
    {
        return this with { Accepted = accepted };
    }

    public string Status
    {
        get
        {
            return Accepted switch
            {
                "y" => "Approved",
                "n" => "Rejected",
                _ => "Undecided"
            };
        }
    }
}

internal partial class SuggestedEditRegex
{

    [GeneratedRegex("<!--(.*?)-->", RegexOptions.IgnoreCase | RegexOptions.Singleline, "en-SE")]
    public static partial Regex HtmlCommentRegex { get; }
}