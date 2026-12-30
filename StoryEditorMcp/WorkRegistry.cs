using System.Collections.Concurrent;

namespace StoryEditorMcp;

public class WorkRegistry
{
    readonly ConcurrentDictionary<int, WorkStatusOrResult> results = new();

    public bool Started(int id)
    {
        return results.TryAdd(id, new StatusInProgress());
    }

    public bool Failed(int id, string reason)
    {
        if (results.ContainsKey(id))
        {
            results[id] = new WorkFailed(reason);

            return true;
        }
        else
            return false;      
    }

    public bool Succeded(int id, string response)
    {
        if (results.ContainsKey(id))
        {
            results[id] = new WorkSucceded(response);

            return true;
        }
        else
            return false;
    }

    public WorkStatusOrResult Status(int id)
    {
        if (results.TryGetValue(id, out WorkStatusOrResult status))
            return status;
        else
            return new WorkFailed("No such work.");
    }
}