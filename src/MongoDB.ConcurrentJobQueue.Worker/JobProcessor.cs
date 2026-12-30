using MongoDB.Bson;
using MongoDB.ConcurrentJobQueue.Core.Abstractions;
using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Worker;

public partial class JobProcessor(
    IJobRepository jobRepository,
    ILogger<JobProcessor> logger) : IJobProcessor
{
    public async Task<long> Process(IReadOnlyList<Job> jobs, CancellationToken cancellationToken)
    {
        LogProcessingJobs(jobs.Count);
        
        var modifiedCount = await jobRepository.CompleteJobs(jobs, cancellationToken);
        
        LogJobsProcessedCount(modifiedCount);
        
        return modifiedCount;
    }

    [LoggerMessage(LogLevel.Information, "Processing {JobCount} jobs")]
    partial void LogProcessingJobs(int jobCount);

    [LoggerMessage(LogLevel.Information, "Jobs processed: {Count}")]
    partial void LogJobsProcessedCount(long count);
}
