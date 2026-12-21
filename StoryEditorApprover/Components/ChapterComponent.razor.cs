using Microsoft.AspNetCore.Components;
using R3;
using StoryEditorLibrary;

namespace StoryEditorApprover.Components;

public partial class ChapterComponent
{
    [Inject]
    ChapterWatcher? Watcher { get; set; } = null;

    IQueryable<Chapter>? chapters = null;

    int currentCount = 0;
    IDisposable? timerSubscription;

    protected override async Task OnInitializedAsync()
    {
        timerSubscription = Observable.Interval(TimeSpan.FromSeconds(1))
    .Subscribe(_ =>
    {
        currentCount++;
        StateHasChanged();
    });

        if (Watcher is ChapterWatcher t)
            await InitWatcherThings(t);
    }

    async Task InitWatcherThings(ChapterWatcher chapterWatcher)
    {
        chapterWatcher.Init(ProcessChapterUpdate);

        Chapter[] t = await chapterWatcher
            .AllChapters();

        chapters ??= t.AsQueryable();
    }

    async Task ProcessChapterUpdate(ChapterChangeType change)
    {
        await InvokeAsync(async () =>
        {
            Task t = change switch
            {
                ChangedChapter e => Changed(e),
                CreatedChapter e => Created(e),
                DeletedChapter e => Deleted(e),
                CompleteRefresh => ReloadAllChapters(),
                NotChapterChange => Task.CompletedTask
            };

            await t;

            StateHasChanged();
        });
    }

    async Task ReloadAllChapters()
    {
        if (Watcher is null)
            return;

        Chapter[] t = await Watcher.AllChapters();

        chapters = t.AsQueryable();
    }

    async Task Created(CreatedChapter e)
    {
        if (Watcher is null)
            return;

        ChapterOrError nc = await Watcher.Chapter(e.Id);

        if (nc is Chapter chapter)
            AddChapter(chapter);
    }


    async Task Deleted(DeletedChapter e)
    {
        if (Watcher is null)
            return;

        ChapterOrError nc = await Watcher.Chapter(e.Id);

        if (nc is Chapter chapter)
            RemoveChapter(chapter);
    }

    async Task Changed(ChangedChapter e)
    {
        if (Watcher is null)
            return;

        ChapterOrError nc = await Watcher.Chapter(e.Id);

        if (nc is Chapter chapter)
            ChangedChapter(chapter);
    }

    void AddChapter(Chapter chapter)
    {
        List<Chapter> t = [chapter];

        if (chapters is not null)
            t = [.. t, .. chapters];

        chapters = t.AsQueryable();
    }


    void RemoveChapter(Chapter chapter)
    {
        List<Chapter> t = [];

        if (chapters is not null)
            t = [.. chapters];

        t.Remove(chapter);

        chapters = t.AsQueryable();
    }

    void ChangedChapter(Chapter chapter)
    {
        var t = chapters?.ToList();
        Chapter? oldChapter = t?.SingleOrDefault(x => x.Id == chapter.Id);

        if (t is not null && oldChapter is not null)
        {
            t.Remove(oldChapter);

            t.Add(chapter);

            chapters = t.AsQueryable();
        }
    }
}