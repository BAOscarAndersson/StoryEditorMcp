using R3;
using StoryEditorLibrary;

namespace StoryEditorApprover;

internal class ChapterWatcher : IDisposable
{
    readonly Observable<ChapterChange> changes;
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

        Observable<ChangeOrNot> changedStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Changed += x,
                x => watcher.Changed -= x)
            .Select(x => ChangeType(x, y => new ChangedChapter(y)));

        Observable<ChangeOrNot> createdStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Created += x,
                x => watcher.Created -= x)
            .Select(x => ChangeType(x, y => new CreatedChapter(y)));

        Observable<ChangeOrNot> deletedStream = Observable
            .FromEvent<FileSystemEventHandler, FileSystemEventArgs>(
                h => (sender, e) => h(e),
                x => watcher.Deleted += x,
                x => watcher.Deleted -= x)
            .Select(x => ChangeType(x, y => new DeletedChapter(y)));

        Observable<ChangeOrNot> refreshStream = Observable
            .Interval(TimeSpan.FromMinutes(1))
            .Select(UpdateChapterNamesAndPublishRefresh);

        changes = Observable
            .Merge(changedStream, createdStream, deletedStream, refreshStream)
            .Where(x => x is ChapterChange)
            .Select(x => (ChapterChange)x.Value);
    }

    static ChangeOrNot ChangeType(
        FileSystemEventArgs x,
        Func<ChapterId, ChapterChange> onSuccess)
    {
        ChapterIdOrError r = StoryTools.PathToChapterId(x.FullPath);

        if (r is ChapterId id)
            return onSuccess(id);
        else
            return new NotAChapterChange();
    }

    ChangeOrNot UpdateChapterNamesAndPublishRefresh(Unit _)
    {
        return (ChapterChange)new CompleteRefresh();
    }

    internal void Init(Func<ChapterChange, Task> processChapterUpdate)
    {
        _fileWatchSubscription = changes
            .ThrottleFirst(TimeSpan.FromMilliseconds(500))
            .DistinctUntilChanged()
            .Subscribe(async changeEvent =>
            {
                await processChapterUpdate(changeEvent);
            });
    }

    public async Task<IEnumerable<Chapter>> AllChapters()
    {
        IEnumerable<Task<ChapterOrError>>? t = storyTools
            .AllChapterIds()
            .Select(async x => await Chapter(x));

        ChapterOrError[]? s = await Task.WhenAll(t);

        IEnumerable<Chapter> v = s
            .Where(x => x is Chapter)
            .Select(x => (Chapter)x.Value);

        return v;
    }

    public async Task<ChapterOrError> Chapter(ChapterId id)
    {
        return await storyTools.Chapter(id);
    }

    public async Task<StringOrError> Approve(SuggestedEdit edit)
    {
        return await storyTools.ApproveEdit(edit);
    }

    public async Task<StringOrError> Reject(SuggestedEdit edit)
    {
        return await storyTools.RejectEdit(edit);
    }

    public async Task<StringOrError> ApplyApprovedEdits(Chapter chapter)
    {
        return await storyTools.ApplyApprovedEdits(chapter.Id);
    }

    public void Dispose()
    {
        watcher.Dispose();
    }
}