using MongoDB.Bson;
using MongoDB.ConcurrentJobQueue.Core.Abstractions;
using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Worker;

public partial class JobProcessor(ILogger<JobProcessor> logger) : IJobProcessor
{
    public Task Process(Job job, CancellationToken token)
    {
        LogProcessingJob(job.Id);
        return Task.CompletedTask;
    }

    [LoggerMessage(LogLevel.Information, "Processing job {JobId}")]
    partial void LogProcessingJob(ObjectId jobId);
}
