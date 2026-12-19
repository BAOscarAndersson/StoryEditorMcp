using StoryEditorLibrary;
using System.Collections.Concurrent;
using System.Reactive.Linq;

namespace StoryEditorApprover;

internal class ChapterWatcher : IDisposable
{
    internal readonly IObservable<ChapterChangeType> changes;
    readonly FileSystemWatcher watcher;
    readonly HashSet<string> chapterNames;

    internal ChapterWatcher(StoryTools storyTools)
    {
        chapterNames = storyTools.AllChapters().ToHashSet();
        string path = storyTools.ChaptersPath();

        watcher = new(path, "*.*")
        {
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,

            EnableRaisingEvents = true
        };

        IObservable<ChapterChangeType>? changedStream = Observable
            .FromEventPattern<FileSystemEventHandler, FileSystemEventArgs>(
            h => watcher.Changed += h,
            h => watcher.Changed -= h)
            .Select(e => (ChapterChangeType)new ChapterChanged(e.EventArgs.FullPath));

        IObservable<ChapterChangeType> createdStream = Observable
            .FromEventPattern<FileSystemEventHandler, FileSystemEventArgs>(
            h => watcher.Created += h,
            h => watcher.Created -= h)
            .Select(e => (ChapterChangeType)new ChapterCreated(e.EventArgs.FullPath));

        IObservable<ChapterChangeType>? deletedStream = Observable
            .FromEventPattern<FileSystemEventHandler, FileSystemEventArgs>(
            h => watcher.Deleted += h,
            h => watcher.Deleted -= h)
            .Select(e => (ChapterChangeType)new ChapterDeleted(e.EventArgs.FullPath));

        changes = Observable.Merge(changedStream, createdStream, deletedStream);
    }

    public HashSet<string> InitialChapters()
    {
        return chapterNames;
    }

    public void Dispose()
    {
        watcher.Dispose();
    }
}