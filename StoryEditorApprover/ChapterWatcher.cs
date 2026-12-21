using R3;
using StoryEditorLibrary;

namespace StoryEditorApprover;

internal class ChapterWatcher : IDisposable
{
    readonly Observable<ChapterChangeType> changes;
    readonly FileSystemWatcher watcher;
    IDisposable? _fileWatchSubscription;
    HashSet<string> chapterNames;
    readonly StoryTools storyTools;

    internal ChapterWatcher(StoryTools storyTools)
    {
        this.storyTools = storyTools;

        chapterNames = storyTools.AllChapters().ToHashSet();

        string path = storyTools.ChaptersPath();

        watcher = new(path, "*.*")
        {
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,

            EnableRaisingEvents = true
        };

        Observable<ChapterChangeType> changedStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Changed += x,
                x => watcher.Changed -= x)
            .Select(x => (ChapterChangeType)new ChangedChapter(x.FullPath));

        Observable<ChapterChangeType> createdStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Created += x,
                x => watcher.Created -= x)
            .Select(x => (ChapterChangeType)new CreatedChapter(x.FullPath));

        Observable<ChapterChangeType> deletedStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Deleted += x,
                x => watcher.Deleted -= x)
            .Select(x => (ChapterChangeType)new DeletedChapter(x.FullPath));

        Observable<ChapterChangeType> refreshStream = Observable
            .Interval(TimeSpan.FromMinutes(1))
            .Select(UpdateChapterNamesAndPublishRefresh);

        changes = Observable.Merge(changedStream, createdStream, deletedStream, refreshStream);

        this.storyTools = storyTools;
    }

    ChapterChangeType UpdateChapterNamesAndPublishRefresh(Unit _)
    {
        chapterNames = storyTools.AllChapters().ToHashSet();

        return new CompleteRefresh();
    }

    internal void Init(Func<ChapterChangeType, Task> processChapterUpdate)
    {
        _fileWatchSubscription = changes
            .ThrottleFirst(TimeSpan.FromMilliseconds(500))
            .DistinctUntilChanged()
            .Subscribe(async changeEvent =>
            {
                await processChapterUpdate(changeEvent);
            });
    }

    public HashSet<string> AllChapters()
    {
        return chapterNames;
    }

    public void Dispose()
    {
        watcher.Dispose();
    }
}