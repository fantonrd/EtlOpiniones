using Etl.Application.Models;
using Etl.Domain.Entities;

namespace Etl.Application.Abstractions;

public interface IStagingWriter
{
    Task<StagingOutput> WriteAsync(
        string sourceName,
        string runId,
        IAsyncEnumerable<RawRecord> records,
        CancellationToken cancellationToken);
}
