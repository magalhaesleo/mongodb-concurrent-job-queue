using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Core.Abstractions;

public interface IJobRepository
{
    Task<long> CompleteJobs(IEnumerable<Job> jobs, CancellationToken cancellationToken);
}
