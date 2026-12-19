namespace StoryEditorLibrary;

public record Error(string Reason, Exception? Ex = null);
