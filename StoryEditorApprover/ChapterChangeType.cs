namespace StoryEditorApprover;

readonly union ChapterChangeType(ChapterChanged, ChapterDeleted, ChapterCreated);

internal record ChapterChanged(string File);
internal record ChapterDeleted(string File);
internal record ChapterCreated(string File);
