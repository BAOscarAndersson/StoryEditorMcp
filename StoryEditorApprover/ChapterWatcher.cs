using R3;
using StoryEditorLibrary;

namespace StoryEditorApprover;

internal class ChapterWatcher : IDisposable
{
    readonly Observable<ChapterChangeType> changes;
    readonly FileSystemWatcher watcher;
    IDisposable? _fileWatchSubscription;
    readonly StoryTools storyTools;

    internal ChapterWatcher(StoryTools storyTools)
    {
        this.storyTools = storyTools;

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
            .Select(x => ChangeType(x, y => new ChangedChapter(y)));

        Observable<ChapterChangeType> createdStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Created += x,
                x => watcher.Created -= x)
            .Select(x => ChangeType(x, y => new CreatedChapter(y)));

        Observable<ChapterChangeType> deletedStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Deleted += x,
                x => watcher.Deleted -= x)
            .Select(x => ChangeType(x, y => new DeletedChapter(y)));

        Observable<ChapterChangeType> refreshStream = Observable
            .Interval(TimeSpan.FromMinutes(1))
            .Select(UpdateChapterNamesAndPublishRefresh);

        changes = Observable.Merge(changedStream, createdStream, deletedStream, refreshStream);

        this.storyTools = storyTools;
    }

    static ChapterChangeType ChangeType(
        FileSystemEventArgs x,
        Func<ChapterId, ChapterChangeType> onSuccess)
    {
        ChapterIdOrError r = StoryTools.PathToChapterId(x.FullPath);

        if (r is ChapterId id)
            return onSuccess(id);
        else
            return new NotChapterChange();
    }

    ChapterChangeType UpdateChapterNamesAndPublishRefresh(Unit _)
    {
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

    public async Task<Chapter[]> AllChapters()
    {
        return await storyTools.AllChapters();
    }

    public async Task<ChapterOrError> Chapter(ChapterId id)
    {
        return await storyTools.Chapter(id);
    }

    public void Dispose()
    {
        watcher.Dispose();
    }
}