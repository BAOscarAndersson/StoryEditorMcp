namespace StoryEditorApprover;

readonly union ChapterChangeType(ChangedChapter, DeletedChapter, CreatedChapter, CompleteRefresh);

internal record ChangedChapter(string File);
internal record DeletedChapter(string File);
internal record CreatedChapter(string File);
internal record CompleteRefresh();
