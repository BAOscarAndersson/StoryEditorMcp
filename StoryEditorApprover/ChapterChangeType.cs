using StoryEditorLibrary;

namespace StoryEditorApprover;

readonly union ChapterChangeType(
    ChangedChapter,
    DeletedChapter,
    CreatedChapter,
    CompleteRefresh,
    NotChapterChange);

internal record ChangedChapter(ChapterId Id);
internal record DeletedChapter(ChapterId Id);
internal record CreatedChapter(ChapterId Id);
internal record CompleteRefresh();
internal record NotChapterChange();
