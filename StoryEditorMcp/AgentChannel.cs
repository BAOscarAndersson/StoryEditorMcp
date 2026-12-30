namespace StoryEditorMcp;

using StoryEditorLibrary;
using System.Threading;
using System.Threading.Channels;

public class AgentChannel
{
    readonly Channel<WorkItem> queue;
    readonly WorkRegistry workRegistry;
    int counter = 0;

    public AgentChannel(WorkRegistry workRegistry, int capacity = 100)
    {
        BoundedChannelOptions options = new (capacity)
        {
            FullMode = BoundedChannelFullMode.Wait
        };

        queue = Channel.CreateBounded<WorkItem>(options);

        this.workRegistry = workRegistry;
    }

    public IntOrError CreateEditSuggestionsForChapter(int chapterNr)
    {
        int id = Interlocked.Increment(ref counter);

        if (queue.Writer.TryWrite(new WorkItem(id, chapterNr)))
        {

            workRegistry.Started(id);

            return id;
        }
        else
            return new Error("");
    }

    public ChannelReader<WorkItem> Reader => queue.Reader;
}