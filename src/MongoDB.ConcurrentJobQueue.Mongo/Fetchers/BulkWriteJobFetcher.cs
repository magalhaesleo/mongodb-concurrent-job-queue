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

        FilterDefinition<Job> isExpired = new BsonDocument("$expr", new BsonDocument("$lt", new BsonArray
        {
            $"${nameof(Job.LockExpiresAt)}",
            "$$NOW"
        }));

        var filter = Builders<Job>.Filter.Eq(x => x.Status, JobStatus.Pending) |
                     (
                         Builders<Job>.Filter.Eq(x => x.Status, JobStatus.Processing) &
                         isExpired
                     );

        var pipeline = new BsonDocument[]
        {
            new("$set", new BsonDocument
            {
                { nameof(Job.Status), JobStatus.Processing },
                { nameof(Job.WorkerId), Environment.MachineName },
                { nameof(Job.LockId), lockId },
                { nameof(Job.LockedAt), new BsonString("$$NOW") },
            }),
            new("$set", new BsonDocument
            {
                {
                    nameof(Job.LockExpiresAt), new BsonDocument
                    {
                        {
                            "$dateAdd", new BsonDocument
                            {
                                { "startDate", $"${nameof(Job.LockedAt)}" },
                                { "unit", "minute" },
                                { "amount", jobFetcherOptions.LockExpirationIntervalInMinutes }
                            }
                        }
                    }
                }
            })
        };

        var update = Builders<Job>.Update.Pipeline(pipeline);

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