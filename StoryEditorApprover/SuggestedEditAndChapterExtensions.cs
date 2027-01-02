using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;
using WordDifferences;

namespace StoryEditorApprover;

static class SuggestedEditAndChapterExtensions
{
    extension(SuggestedEdit se)
    {
        public string Id 
        { 
            get
            {
                if (se.StartIndex is int i)
                    return $"SuggestionNrId{i}";
                else
                    return "";
            }
        }

        public string Colour
        {
            get
            {
                if (se.IsApprovedOrRejected())
                    return "var(--colorStatusSuccessBackground3)"; 
                else
                    return "var(--colorStatusDangerBackground3)";
            }
        }

        public MarkupString EditsWithInsertionsMarked()
        {
            List<WordDiff> diffs = Diff.Compare(se.Original, se.Edit);

            var t = diffs
                .Where(x => x is not DeleteDiff)
                .Select(ToStringWithColoursAndStuff);

            string s = string.Join(" ", t);

            return (MarkupString)s;

            string ToStringWithColoursAndStuff(WordDiff diff)
            {
                return diff switch
                {
                    InsertDiff i => $"<span style='color: green;'>{i.Word}</span>",
                    DeleteDiff d => d.Word,
                    MatchDiff m => m.Word
                };
            }
        }

        public MarkupString OriginalWithDeletionsMarked()
        {
            List<WordDiff> diffs = Diff.Compare(se.Original, se.Edit);

            var t = diffs
                .Where(x => x is not InsertDiff)
                .Select(ToStringWithColoursAndStuff);

            string s = string.Join(" ", t);

            return (MarkupString)s;

            string ToStringWithColoursAndStuff(WordDiff diff)
            {
                return diff switch
                {
                    InsertDiff i => i.Word,
                    DeleteDiff d => $"<span style='color: red;'>{d.Word}</span>",
                    MatchDiff m => m.Word
                };
            }
        }
    }

    extension(Chapter chapter)
    {
        public string MenuInformation
        {
            get
            {
                if (chapter.Edits.Length == 0)
                    return $"{chapter.Id.Id}";
                else
                    return $"{chapter.Id.Id} ({chapter.Edits.Length})";
            }
        }

        public List<ChapterContent> Content()
        {
            List<SuggestedEdit>? edits = chapter.Edits.ToList();
            edits.Reverse();
            string text = chapter.Text;
            List<ChapterContent> chapterContents = [];

            if (edits.Count == 0)
                return [ToMarkup(text)];

            foreach (SuggestedEdit edit in edits)
            {
                ReadOnlySpan<char> b = PartBeforeEdit(text, edit);
                ReadOnlySpan<char> a = PartAfterEdit(ref text, edit);
                
                MarkupString before = ToMarkup(b);
                MarkupString after = ToMarkup(a);

                chapterContents.Add(before);
                chapterContents.Add(edit);
                chapterContents.Add(after);
            }

            return chapterContents;

            static MarkupString ToMarkup(ReadOnlySpan<char> x)
            {
                return (MarkupString)x.ToString().Replace("\n", "<br />");
            }
        }   
    }

    static ReadOnlySpan<char> PartAfterEdit(ref string text, SuggestedEdit edit)
    {
        int? i = edit.StartIndex;
        int length = edit.Original.Length;



        if (i is int index)
        {
            var t = text.AsSpan().Slice(index + length); ;

            text = text.Substring(0, index);

            return t;
        }
        else
            return "";
    }

    static ReadOnlySpan<char> PartBeforeEdit(string text, SuggestedEdit edit)
    {
        int? i = edit.StartIndex;

        if (i is int index)
            return text.AsSpan().Slice(0, index);
        else
            return "";
    }
}
