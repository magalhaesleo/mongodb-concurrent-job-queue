using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.ConcurrentJobQueue.Core.Abstractions;
using MongoDB.ConcurrentJobQueue.Core.Models;
using MongoDB.ConcurrentJobQueue.Core.Options;
using MongoDB.Driver;

namespace MongoDB.ConcurrentJobQueue.Mongo.Fetchers;

public class BulkWriteJobFetcher(
    IMongoDatabase mongoDatabase,
    IOptions<JobFetcherOptions> options) : IJobFetcher
{
    
    public async Task<IReadOnlyList<Job>> FetchJobs(CancellationToken cancellationToken)
    {
        var collection = mongoDatabase.GetCollection<Job>(Job.CollectionName);

        var lockId = ObjectId.GenerateNewId();
        var jobFetcherOptions = options.Value;
        var now = DateTime.UtcNow;

        var filter = Builders<Job>.Filter
            .Where(x => x.Status == JobStatus.Pending ||
                        (x.Status == JobStatus.Processing && x.LockExpiresAt < now));

        var update = Builders<Job>.Update
            .Set(x => x.Status, JobStatus.Processing)
            .Set(x => x.WorkerId, Environment.MachineName)
            .Set(x => x.LockId, lockId)
            .Set(x => x.LockedAt, now)
            .Set(x => x.LockExpiresAt, now.AddMinutes(jobFetcherOptions.LockExpirationIntervalInMinutes));

        var batchSize = jobFetcherOptions.BatchSize;

        var updates = Enumerable.Repeat(new UpdateOneModel<Job>(filter, update), batchSize);

        var writeResult = await collection.BulkWriteAsync(
            updates,
            new BulkWriteOptions { IsOrdered = false },
            cancellationToken: cancellationToken);

        if (!writeResult.IsAcknowledged || writeResult.ModifiedCount == 0)
            return [];

        var jobs = await collection
            .Find(x => x.Status == JobStatus.Processing && x.LockId == lockId)
            .ToListAsync(cancellationToken);

        return jobs;
    }
}