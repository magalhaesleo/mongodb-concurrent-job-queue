using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Core.Abstractions;

public interface IJobFetcher
{
    Task<IReadOnlyList<Job>> FetchJobs(CancellationToken cancellationToken);
}