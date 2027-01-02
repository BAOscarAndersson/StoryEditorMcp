using System.Text.RegularExpressions;

namespace StoryEditorLibrary;

public partial class StoryTools(string path)
{
    public string ChaptersPath()
    {
        return Path.Combine(path, "Chapters");
    }

    string RejectedEditsPath()
    {
        return Path.Combine(path, "RejectedEdits");
    }

    string Words()
    {
        return Path.Combine(path, "words.md");
    }

    public ChapterId[] AllChapterIds()
    {
        return Directory
            .GetFiles(ChaptersPath())
            .Select(PathToChapterId)
            .Where(x => x is ChapterId)
            .Select(x => (ChapterId)x.Value)
            .ToArray();
    }

    public static ChapterIdOrError PathToChapterId(string fullPath)
    {
        try
        {
            string fileName = Path.GetFileName(fullPath);

            string[] t = fileName.Split(" ");

            if (t.Length != 2 || t[0] != "Chapter")
                return Error();

            string[] s = t[1].Split(".");

            if (s.Length != 2 || s[1] != "md")
                return Error();

            int id = int.Parse(s[0]);

            return new ChapterId(id);
        }
        catch
        {
            return Error();
        }

        static Error Error()
        {
            return new Error("Not a chapter name");
        }
    }

    public async Task<StringOrError> ApplyApprovedEdits(ChapterId id)
    {
        try
        {
            StringOrError t = await ApplyAllApprovedEdits(id);

            return t;
        }
        catch (Exception ex)
        {
            return new Error("Could not apply approved suggestions.", ex);
        }
    }

    public async Task<StringOrError> ReadChapter(int chapter)
    {
        return await ReadChapter(new ChapterId(chapter));
    }

    public async Task<StringOrError> ReadChapter(ChapterId id)
    {
        try
        {
            string filePath = ChapterFilePath(id);

            return await File.ReadAllTextAsync(filePath);
        }
        catch (Exception ex)
        {
            return new Error("Chapter does not exist.", ex);
        }
    }

    public async Task<StringOrError> ReadRejectedEditsForChapter(ChapterId chapter)
    {
        try
        {
            string filePath = Path.Combine(RejectedEditsPath(), $"Chapter {chapter.Id}.md");

            return await File.ReadAllTextAsync(filePath);
        }
        catch (Exception ex)
        {
            return new Error("No edits for the chapter found.", ex);
        }
    }

    public async Task<StringOrError> ReadWords()
    {
        try
        {
            return await File.ReadAllTextAsync(Words());
        }
        catch (Exception ex)
        {
            return new Error("No words found.", ex);
        }
    }

    public async Task<StringOrError> SuggestEdit(SuggestedEdit suggestedEdit)
    {
        if (ContainsAnyHtmlCrap(suggestedEdit.Edit, suggestedEdit.Reason, suggestedEdit.Original))
            return new Error("Edits should not contain html.");

        try
        {
            string path = ChapterFilePath(suggestedEdit.ChapterId);

            string t = await File.ReadAllTextAsync(path);

            IntOrError i = FindSingleOccurrence(t, suggestedEdit.Original);

            return i switch
            {
                int index => await TryApplySuggestedEdit(t, index, suggestedEdit),
                Error error => error
            };
        }
        catch (Exception ex)
        {
            return new Error("Could not add edit suggestion.", ex);
        }
    }

    public async Task<StringOrError> ApproveEdit(SuggestedEdit suggestedEdit)
    {
        SuggestedEdit approvedEdit = suggestedEdit.Approved();

        return await UpdateEdit(approvedEdit);
    }

    public async Task<StringOrError> RejectEdit(SuggestedEdit suggestedEdit)
    {
        SuggestedEdit rejectedEdit = suggestedEdit.Rejected();

        return await UpdateEdit(rejectedEdit);
    }

    async Task<StringOrError> UpdateEdit(SuggestedEdit suggestedEdit)
    {
        ChapterId id = suggestedEdit.ChapterId;
        int? i = suggestedEdit.StartIndex;

        StringOrError c = await ReadChapter(id);

        if (c is string chapter && i is int index)
        {
            CommentAndChapterOrError t = GetCommentBeforeIndex(chapter, index);

            if (t is CommentAndChapter cc)
            {
                string comment = cc.Comment;

                SuggestedEdit? oldSuggestion = SuggestedEdit.FromHtmlComment(id, index, comment);

                if (oldSuggestion is null)
                    return new Error("The old edit was not found");

                string chapterWithoutEditComment = cc.Chapter;

                return await TryApplySuggestedEdit(chapterWithoutEditComment, index, suggestedEdit);
            }
        }

        return new Error("The edit was not found");
    }

    public async Task<ChapterOrError> Chapter(ChapterId id)
    {
        StringOrError t = await ReadChapter(id);

        return t switch
        {
            string s => Chapter(id, s),
            Error e => e
        };
    }

    static ChapterOrError Chapter(ChapterId id, string chapter)
    {
        string displayText = ChapterWithoutSuggestedEdits(chapter);

        SuggestedEdit[] ss = SuggestedEdits(chapter, id, displayText);

        return new Chapter(id, displayText, ss);
    }

    public static IntOrError FindSingleOccurrence(string chapter, string toEdit)
    {
        if (string.IsNullOrEmpty(toEdit))
            return new Error("The edit can not be empty.");

        int firstIndex = chapter.IndexOf(toEdit);
        if (firstIndex == -1)
            return new Error("Could not find the edit in the chapter.");

        int secondIndex = chapter.IndexOf(toEdit, firstIndex + 1);

        if (secondIndex == -1)
            return firstIndex;
        else
            return new Error("There are multiple occurrences of the edit. It must be unique.");
    }

    static SuggestedEdit[] SuggestedEdits(string chapterText, ChapterId id, string displayText)
    {
        if (string.IsNullOrWhiteSpace(chapterText))
            return [];

        Regex? regex = SuggestedEditRegex.HtmlCommentRegex;
        MatchCollection matches = regex.Matches(chapterText);

        SuggestedEdit[] ss = matches
            .Select(x => (x.Index, x.Value))
            .Where(x => x.Value is not null)
            .Select(StringToEdit)
            .Where(x => x is not null)
            .Select(x => x!)
            .ToArray();

        return ss;

        SuggestedEdit? StringToEdit((int, string) x)
        {
            SuggestedEdit? t = SuggestedEdit.FromHtmlComment(id, x.Item1, x.Item2);

            return t;
        }
    }

    static string ChapterWithoutSuggestedEdits(string chapter)
    {
        string cleanedString = SuggestedEditRegex.HtmlCommentRegex.Replace(chapter, "");
        return cleanedString;
    }

    static bool ContainsAnyHtmlCrap(params string[] strings)
    {
        foreach (string s in strings)
            if (ContainsAnyHtmlCrap(s))
                return true;

        return false;
    }

    static bool ContainsAnyHtmlCrap(string s)
    {
        const string htmlChars = "<>&";
        return s.Any(htmlChars.Contains);
    }

    async Task<StringOrError> TryApplySuggestedEdit(
        string chapter,
        int index,
        SuggestedEdit suggestedEdit)
    {
        SuggestedEdit editWithIndex = EditWithIndex(index, suggestedEdit);

        string before = chapter.Substring(0, index);
        string after = chapter.Substring(index);

        string edit = editWithIndex.AsHtmlComment();

        string editedChapter = before + edit + after;

        string chapterPath = ChapterFilePath(suggestedEdit.ChapterId);

        try
        {
            await File.WriteAllTextAsync(chapterPath, editedChapter);

            return "Suggested edit added.";
        }
        catch (Exception ex)
        {
            return new Error("Could not add the suggested edit due to file system error.", ex);
        }
    }

    static SuggestedEdit EditWithIndex(int index, SuggestedEdit suggestedEdit)
    {
        if (suggestedEdit.StartIndex is null)
            return suggestedEdit with { StartIndex = index };
        else
            return suggestedEdit;
    }

    string ChapterFilePath(ChapterId chapter)
    {
        return Path.Combine(ChaptersPath(), $"Chapter {chapter.Id}.md");
    }

    string RejectedEditFilePath(ChapterId chapter)
    {
        return Path.Combine(RejectedEditsPath(), $"Chapter {chapter.Id}.md");
    }

    async Task<StringOrError> ApplyAllApprovedEdits(ChapterId chapter)
    {
        string path = ChapterFilePath(chapter);

        (SuggestedEdit, string)? se = null;

        do
        {
            string chapterText = await File.ReadAllTextAsync(path);

            se = ExtractFirstSuggestion(chapterText, chapter);

            if (se is (SuggestedEdit suggestedEdit, string modifiedChapter))
            {
                if (suggestedEdit.IsRejected())
                    await MoveToRejected(suggestedEdit, modifiedChapter);
                else
                {
                    IntOrError i = FindSingleOccurrence(modifiedChapter, suggestedEdit.Original);

                    if (i is Error error)
                        return error;
                    else if (i is int index)
                        await ApplyEdit(index, suggestedEdit, modifiedChapter);
                }
            }
        }
        while (se is not null);

        return "Edit applied.";
    }

    async Task MoveToRejected(SuggestedEdit suggestedEdit, string editedChapter)
    {
        string rejectedPath = RejectedEditFilePath(suggestedEdit.ChapterId);

        File.AppendAllText(rejectedPath, suggestedEdit.AsHtmlComment() + Environment.NewLine);

        string chapterPath = ChapterFilePath(suggestedEdit.ChapterId);

        await File.WriteAllTextAsync(chapterPath, editedChapter);
    }

    async Task ApplyEdit(int index, SuggestedEdit suggestedEdit, string chapter)
    {
        string? edit = suggestedEdit.Edit;

        string before = chapter.Substring(0, index);
        string after = chapter.Substring(index + suggestedEdit.Original.Length);

        string editedChapter = CollapseNewlines(before + edit + after);

        string chapterPath = ChapterFilePath(suggestedEdit.ChapterId);

        await File.WriteAllTextAsync(chapterPath, editedChapter);
    }

    static string CollapseNewlines(string input)
    {
        return ThreeOrMoreNewlines.Replace(input, match =>
        {
            if (match.Value.StartsWith("\r\n"))
                return "\r\n\r\n";
            else
                return "\n\n";
        });
    }

    static (SuggestedEdit suggestedEdit, string modifiedChapter)?
        ExtractFirstSuggestion(string chapterText, ChapterId id)
    {
        if (string.IsNullOrWhiteSpace(chapterText))
            return null;

        Regex? regex = SuggestedEditRegex.HtmlCommentRegex;
        MatchCollection matches = regex.Matches(chapterText);

        Match? match = matches.FirstOrDefault();

        if (match is null)
            return null;

        string? t = match.Value;

        if (t is null)
            return null;

        SuggestedEdit? se = SuggestedEdit.FromHtmlComment(id, match.Index, t);

        if (se is null)
            return null;

        if (!se.IsApprovedOrRejected())
            return null;

        int i = chapterText.IndexOf(t);

        if (i == -1)
            return null;

        string modifiedChapter = chapterText.Remove(i, t.Length);

        return (se, modifiedChapter);
    }

    public CommentAndChapterOrError GetCommentBeforeIndex(string chapter, int index)
    {
        if (index < 0 || index + 4 > chapter.Length)
            return new Error("chapter too short or index outside of chapter.");

        string beforeIndex = chapter.Substring(index, 4);

        if (beforeIndex != "<!--")
            return new Error("Could not find the start of the html-comment.");

        int endMarkerIndex = chapter.IndexOf("-->", index + 4);

        if (endMarkerIndex == -1)
            return new Error("Unclosed comment");

        int endIndex = endMarkerIndex + 3;

        int commentLength = endIndex - index;
        string comment = chapter.Substring(index, commentLength);

        string chapterWithoutComment = chapter.Remove(index, commentLength);

        return new CommentAndChapter(comment, chapterWithoutComment);
    }


    [GeneratedRegex(@"(?:\r\n|\n){3,}")]
    static partial Regex ThreeOrMoreNewlines { get; }

}
