using System.Text.RegularExpressions;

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
        return $"""

                <!-- 
                Orig: {Original}
                Edit: {Edit}
                Reason: {Reason}
                Accepted: {Accepted}
                -->

                """;
    }

    public static SuggestedEdit? FromHtmlComment(ChapterId id, string htmlComment)
    {
        try
        {
            string[] t = Lines(htmlComment);

            string origRow = t[1];
            string editRow = t[2];
            string reasonRow = t[3];
            string acceptedRow = t[4];

            var edit = new SuggestedEdit(
                id,
                V(origRow),
                V(editRow),
                V(reasonRow),
                V(acceptedRow));

            return edit;

            static string V(string s)
            {
                return s.Split(':')[1].TrimStart().TrimEnd();
            }
        }
        catch
        {
            return null;
        }
    }

    private static string[] Lines(string htmlComment)
    {
        string[] t = htmlComment.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        if (t.Length == 6)
            return t;

        t = htmlComment.Split("\n", StringSplitOptions.RemoveEmptyEntries);

        if (t.Length == 6)
            return t;

        throw new Exception("new lines are messed up.");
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