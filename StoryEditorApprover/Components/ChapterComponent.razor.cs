using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;

namespace StoryEditorApprover.Components;

public partial class ChapterComponent
{
    [Inject]
    ChapterWatcher? Watcher { get; set; } = null;

    IQueryable<ChapterId>? chapterIds = null;

    Chapter? openChapter = null;


    protected override async Task OnInitializedAsync()
    {
        if (Watcher is ChapterWatcher t)
            await InitWatcherThings(t);
    }

    async Task InitWatcherThings(ChapterWatcher chapterWatcher)
    {
        chapterWatcher.Init(ProcessChapterUpdate);

        ChapterId[] t = chapterWatcher.AllChapters();

        chapterIds ??= t.AsQueryable();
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

        chapterIds = t.AsQueryable();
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
            await ReloadOpenChapter(watcher, e.Id);
    }

    void AddChapter(ChapterId chapter)
    {
        List<ChapterId> t = [chapter];

        if (chapterIds is not null)
            t = [.. t, .. chapterIds];

        chapterIds = t.AsQueryable();
    }


    void RemoveChapter(ChapterId id)
    {
        List<ChapterId> t = [];

        if (chapterIds is not null)
            t = [.. chapterIds];

        t.Remove(id);

        chapterIds = t.AsQueryable();
    }


    async Task ReloadOpenChapter(ChapterWatcher watcher, ChapterId id)
    {
        var t = await watcher.Chapter(id);

        if (t is Chapter chapter)
            openChapter = chapter;
    }
}