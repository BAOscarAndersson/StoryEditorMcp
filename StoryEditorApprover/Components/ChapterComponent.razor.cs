using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;
using System.Runtime.CompilerServices;

namespace StoryEditorApprover.Components;

public partial class ChapterComponent
{
    [Inject]
    ChapterWatcher? Watcher { get; set; } = null;

    IQueryable<ChapterId> chapterIds = Array.Empty<ChapterId>().AsQueryable();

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

        SetChapterIds(t);
    }

    async Task HandleValueChange(ChapterId id)
    {
        if (Watcher is ChapterWatcher watcher)
            await UpdateOpenChapter(id, watcher);

        await InvokeAsync(StateHasChanged);
    }

    MarkupString OpenChapterText()
    {
        string? t = openChapter?.Text.Replace("\n", "<br />");

        if (t is string s)
            return (MarkupString)s;
        else 
            return (MarkupString)"""







                """;
    }

    async Task UpdateOpenChapter(ChapterId id, ChapterWatcher watcher)
    {
        ChapterOrError t = await watcher.Chapter(id);

        if (t is Chapter c)
            openChapter = c;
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


    async Task ReloadOpenChapter(ChapterWatcher watcher, ChapterId id)
    {
        var t = await watcher.Chapter(id);

        if (t is Chapter chapter)
            openChapter = chapter;
    }

    void SetChapterIds(IEnumerable<ChapterId> newChapterIds)
    {
        chapterIds = newChapterIds.OrderBy(x => x.Id).AsQueryable();
    }
}