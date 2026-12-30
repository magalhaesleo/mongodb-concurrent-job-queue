using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Core.Abstractions;

public interface IJobProcessor
{
    Task<long> Process(IReadOnlyList<Job> jobs, CancellationToken cancellationToken);
}