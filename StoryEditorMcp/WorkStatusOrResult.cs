namespace StoryEditorMcp;

public union WorkStatusOrResult(StatusInProgress, WorkSucceded, WorkFailed);

public record StatusInProgress();

public record WorkSucceded(string Result);

public record WorkFailed(string error);