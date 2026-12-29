using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;

namespace StoryEditorApprover.Components;

public partial class ChapterComponent
{
    [Inject]
    ChapterWatcher? Watcher { get; set; } = null;

    IQueryable<ChapterId> chapterIds = Array.Empty<ChapterId>().AsQueryable();

    Chapter? openChapter = null;

    List<ChapterContent> openChapterContent = [];

    bool isInReviewMode = true;


    protected override async Task OnInitializedAsync()
    {
        if (Watcher is ChapterWatcher t)
            await InitWatcherThings(t);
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

        ChapterId[] t = chapterWatcher.AllChapters();

        SetChapterIds(t);
    }

    async Task HandleValueChange(ChapterId id)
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

        ChapterId[] t = Watcher.AllChapters();

        SetChapterIds(t);

        if (openChapter?.Id is ChapterId id)
            await UpdateOpenChapter(id, Watcher);
    }

    async Task Created(CreatedChapter e)
    {
        if (Watcher is null)
            return;

        AddChapter(e.Id);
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

    void AddChapter(ChapterId chapter)
    {
        List<ChapterId> t = [chapter];

        if (chapterIds is not null)
            t = [.. t, .. chapterIds];

        SetChapterIds(t);
    }


    void RemoveChapter(ChapterId id)
    {
        List<ChapterId> t = [];

        if (chapterIds is not null)
            t = [.. chapterIds];

        t.Remove(id);

        SetChapterIds(t);
    }

    void SetChapterIds(IEnumerable<ChapterId> newChapterIds)
    {
        chapterIds = newChapterIds.OrderBy(x => x.Id).AsQueryable();
    }
}