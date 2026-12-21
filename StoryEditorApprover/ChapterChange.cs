using StoryEditorLibrary;

namespace StoryEditorApprover;

readonly union ChangeOrNot(ChapterChange, NotAChapterChange);

readonly union ChapterChange(
    ChangedChapter,
    DeletedChapter,
    CreatedChapter,
    CompleteRefresh);

internal record ChangedChapter(ChapterId Id);
internal record DeletedChapter(ChapterId Id);
internal record CreatedChapter(ChapterId Id);
internal record CompleteRefresh();
internal record NotAChapterChange();
