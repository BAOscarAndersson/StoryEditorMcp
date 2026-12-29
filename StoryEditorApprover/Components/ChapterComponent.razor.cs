using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;

namespace StoryEditorApprover.Components;

public partial class ChapterComponent
{
    [Inject]
    ChapterWatcher? Watcher { get; set; } = null;

    IEnumerable<Chapter> chapters = [];

    Chapter? openChapter = null;

    List<ChapterContent> openChapterContent = [];

    bool isInReviewMode = true;


    protected override async Task OnInitializedAsync()
    {
        if (Watcher is ChapterWatcher t)
            await InitWatcherThings(t);
    }

    IEnumerable<ChapterId> ChapterIdsInMenu()
    {
        if (isInReviewMode)
            return chapters
                .Where(x => x.Edits.Length > 0)
                .Select(x => x.Id)
                .OrderBy(x => x.Id);
        else
            return chapters
                .Select(x => x.Id)
                .OrderBy(x => x.Id);
    }

    string MenuInformation(ChapterId id)
    {
        Chapter? c = chapters.SingleOrDefault(x => x.Id == id);

        if (c is Chapter chapter)
            return chapter.MenuInformation;
        else
            return $"{id.Id}";
    }

    async Task ApplyApprovedEdits()
    {
        if (openChapter is Chapter chapter && Watcher is ChapterWatcher watcher)
            await watcher.ApplyApprovedEdits(chapter);

        await UpdateOpenChapter();
    }

    async Task RejectSuggestion(SuggestedEdit edit)
    {
        if (Watcher is ChapterWatcher watcher)
            await Reject(edit, watcher);

        await UpdateOpenChapter();
    }

    async Task ApproveSuggestion(SuggestedEdit edit)
    {
        if (Watcher is ChapterWatcher watcher)
            await Approve(edit, watcher);

        await UpdateOpenChapter();
    }

    static async Task Reject(SuggestedEdit edit, ChapterWatcher watcher)
    {
        await watcher.Reject(edit);
    }

    static async Task Approve(SuggestedEdit edit, ChapterWatcher watcher)
    {
        await watcher.Approve(edit);
    }


    async Task InitWatcherThings(ChapterWatcher chapterWatcher)
    {
        chapterWatcher.Init(ProcessChapterUpdate);

        IEnumerable<Chapter> t = await chapterWatcher.AllChapters();

        SetChapters(t);
    }

    async Task HandleChapterChange(ChapterId id)
    {
        if (Watcher is ChapterWatcher watcher)
            await UpdateOpenChapter(id, watcher);

        await InvokeAsync(StateHasChanged);
    }

    async Task UpdateOpenChapter(ChapterId id, ChapterWatcher watcher)
    {
        ChapterOrError t = await watcher.Chapter(id);

        if (t is Chapter c)
        {
            openChapter = c;

            openChapterContent = openChapter.Content();
        }
    }

    async Task UpdateOpenChapter()
    {
        if (openChapter?.Id is ChapterId id && Watcher is ChapterWatcher watcher)
            await UpdateOpenChapter(id, watcher);
    }

    async Task ProcessChapterUpdate(ChapterChange change)
    {
        await InvokeAsync(async () =>
        {
            Task t = change switch
            {
                ChangedChapter e => Changed(e),
                CreatedChapter e => Created(e),
                DeletedChapter e => Deleted(e),
                CompleteRefresh => ReloadAllChapters()
            };

            await t;

            StateHasChanged();
        });
    }

    async Task ReloadAllChapters()
    {
        if (Watcher is null)
            return;

        IEnumerable<Chapter> t = await Watcher.AllChapters();

        SetChapters(t);

        if (openChapter?.Id is ChapterId id)
            await UpdateOpenChapter(id, Watcher);
    }

    async Task Created(CreatedChapter e)
    {
        if (Watcher is null)
            return;

        ChapterOrError c = await Watcher.Chapter(e.Id);

        if (c is Chapter chapter)
            AddChapter(chapter);
    }


    async Task Deleted(DeletedChapter e)
    {
        if (Watcher is null)
            return;

        RemoveChapter(e.Id);
    }

    async Task Changed(ChangedChapter e)
    {
        if (Watcher is ChapterWatcher watcher && openChapter?.Id == e.Id)
            await UpdateOpenChapter(e.Id, watcher);
    }

    void AddChapter(Chapter chapter)
    {
        List<Chapter> t = [chapter];

        if (chapters is not null)
            t = [.. t, .. chapters];

        SetChapters(t);
    }


    void RemoveChapter(ChapterId id)
    {
        IEnumerable<Chapter>? t = chapters.Where(x => x.Id != id);

        SetChapters(t);
    }

    void SetChapters(IEnumerable<Chapter> newChapters)
    {
        chapters = newChapters;
    }
}