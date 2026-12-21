using Microsoft.AspNetCore.Components;
using R3;

namespace StoryEditorApprover.Components;

public partial class Chapter
{
    [Inject]
    ChapterWatcher? Watcher { get; set; } = null;

    IQueryable<string>? chapterNames = null;

    int currentCount = 0;
    IDisposable? subscription;

    protected override void OnInitialized()
    {
        subscription = Observable.Interval(TimeSpan.FromSeconds(1))
    .Subscribe(_ =>
    {
        currentCount++;
        StateHasChanged();
    });

        if (Watcher is ChapterWatcher t)
            InitWatcherThings(t);
    }

    void InitWatcherThings(ChapterWatcher chapterWatcher)
    {
        chapterWatcher.Init(ProcessChapterUpdate);

        chapterNames ??= chapterWatcher
            .AllChapters()
            .AsQueryable();

        Console.WriteLine($"chapterNames init count:{chapterNames.Count()}");
    }

    async Task ProcessChapterUpdate(ChapterChangeType change)
    {
        await InvokeAsync(() =>
        {
            _ = change switch
            {
                ChangedChapter e => Changed(e),
                CreatedChapter e => Created(e),
                DeletedChapter e => Deleted(e),
                CompleteRefresh => Refresh()
            };

            StateHasChanged();
        });
    }

    bool Refresh()
    {
        chapterNames = Watcher?
            .AllChapters()
            .AsQueryable();

        return true;
    }

    bool Created(CreatedChapter e)
    {
        List<string> t = [e.File];

        if (chapterNames is not null)
            t = [.. t, .. chapterNames];

        chapterNames = t.AsQueryable();

        Console.WriteLine($"chapterNames count:{chapterNames.Count()}");

        return true;
    }

    bool Deleted(DeletedChapter e)
    {
        List<string> t = [];

        if (chapterNames is not null)
            t = [.. chapterNames];

        t.Remove(e.File);

        chapterNames = t.AsQueryable();

        Console.WriteLine($"chapterNames count:{chapterNames.Count()}");

        return true;
    }

    bool Changed(ChangedChapter e)
    {
        List<string> t = [e.File];

        if (chapterNames is not null)
            t = [.. t, .. chapterNames];

        chapterNames = t.AsQueryable();

        Console.WriteLine($"chapterNames count:{chapterNames.Count()}");

        return true;
    }
}
