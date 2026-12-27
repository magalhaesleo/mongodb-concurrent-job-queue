using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Core.Abstractions;

public interface IJobFetcher
{
    Task<IEnumerable<Job>> FetchJobs(CancellationToken cancellationToken);
}