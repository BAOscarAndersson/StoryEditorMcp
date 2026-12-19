using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;
using System.Reactive.Linq;

namespace StoryEditorApprover.Components.Pages;

public partial class Chapter
{
    [Inject]
    ChapterWatcher? Watcher { get; set; } = null;
    IDisposable? _fileWatchSubscription;
    IQueryable<string>? chapterNames;

    protected override async Task OnInitializedAsync()
    {
        if (Watcher is ChapterWatcher t)
            InitWatcherThings(t);
    }

    private void InitWatcherThings(ChapterWatcher t)
    {
        chapterNames = t.InitialChapters().AsQueryable();

        _fileWatchSubscription = t
            .changes.Throttle(TimeSpan.FromMilliseconds(500))
            .DistinctUntilChanged()
            .Subscribe(async changeEvent =>
            {
                await ProcessChapterUpdateAsync(changeEvent);
            });
    }


    async Task ProcessChapterUpdateAsync(ChapterChangeType change)
    {
        Task t = change switch
        {
            ChapterChanged e => LogChanged(e),
            ChapterCreated e => LogCreated(e),
            ChapterDeleted e => LogDeleted(e)
        };

        await t;
    }

    async Task LogCreated(ChapterCreated e)
    {
        Console.WriteLine($"Was created? {e.File}");
    }

    async Task LogDeleted(ChapterDeleted e)
    {
        Console.WriteLine($"Was deleted? {e.File}");
    }

    async Task LogChanged(ChapterChanged e)
    {
        Console.WriteLine($"Was changed? {e.File}");
    }
}
