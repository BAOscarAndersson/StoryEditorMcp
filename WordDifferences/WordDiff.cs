namespace WordDifferences;

public union WordDiff(MatchDiff, InsertDiff, DeleteDiff);

public record MatchDiff(string Word);
public record InsertDiff(string Word);
public record DeleteDiff(string Word);

