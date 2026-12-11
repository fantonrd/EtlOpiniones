namespace Etl.Application.Models;

public sealed record StagingOutput(string FilePath, long RecordCount);

public sealed record SourceResult(
    string Source,
    bool Success,
    long Records,
    TimeSpan Elapsed,
    string? StagingFile,
    string? Error);
