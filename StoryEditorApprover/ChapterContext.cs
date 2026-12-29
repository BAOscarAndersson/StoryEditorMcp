using StoryEditorLibrary;

namespace StoryEditorApprover;

public record ChapterContext(
    Chapter? Chapter,
    List<ChapterContent> Content,
    Action<SuggestedEdit?> OnApprove,
    Action<SuggestedEdit?> OnReject,
    Action OnApply
);