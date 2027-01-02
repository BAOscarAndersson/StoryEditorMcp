namespace WordDifferences;

public class Diff
{
    public static List<WordDiff> Compare(string original, string edited)
    {
        StringSplitOptions r = StringSplitOptions.RemoveEmptyEntries;

        List<string> wordsOrig = original.Split([' ', '\n', '\r'], r).ToList();
        List<string> wordsEdit = edited.Split([' ', '\n', '\r'], r).ToList();

        return CompareWords(wordsOrig, wordsEdit);
    }

    static List<WordDiff> CompareWords(List<string> os, List<string> es)
    {
        if (os.Count == 0)
            return es.Select(w => (WordDiff)new InsertDiff(w)).ToList();

        if (es.Count == 0)
            return os.Select(w => (WordDiff)new DeleteDiff(w)).ToList();

        string o = os[0];
        string e = es[0];

        if (o == e)
        {
            List<WordDiff> t = CompareWords([.. os.Skip(1)], [.. es.Skip(1)]);

            return [new MatchDiff(e), .. t];
        }

        int insertIdx = es.IndexOf(o, 1);
        if (insertIdx != -1)
        {
            IEnumerable<InsertDiff> insertedWords = es
                .Take(insertIdx)
                .Select(w => new InsertDiff(w));

            if (insertedWords.Count() * 2 < es.Count())
            {
                List<WordDiff> r = CompareWords(os, es.Skip(insertIdx).ToList());
                return [.. insertedWords, .. r];
            }
        }

        int deleteIdx = os.IndexOf(e, 1);
        if (deleteIdx != -1)
        {
            IEnumerable<DeleteDiff> deletedWords = os
                .Take(deleteIdx)
                .Select(w => new DeleteDiff(w));

            if (deletedWords.Count() * 2 < es.Count())
            {
                List<WordDiff> r = CompareWords([.. os.Skip(deleteIdx)], es);
                return [.. deletedWords, .. r];
            }

        }
        List<WordDiff> r1 = CompareWords([.. os.Skip(1)], [.. es.Skip(1)]);

        return [new DeleteDiff(o), new InsertDiff(e), .. r1];
    }
}