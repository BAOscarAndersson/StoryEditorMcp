namespace StoryEditorLibrary;

public union StringOrError(string, Error);

public union CommentAndChapterOrError(CommentAndChapter, Error);


struct CommentAndChapter
{
    public string Comment, Chapter;

    public CommentAndChapter(string comment, string chapter) : this()
    {
        Comment = comment;
        Chapter = chapter;
    }
}