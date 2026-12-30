using MongoDB.ConcurrentJobQueue.Core.Abstractions;
using MongoDB.ConcurrentJobQueue.Core.Models;
using MongoDB.Driver;

namespace MongoDB.ConcurrentJobQueue.Mongo.Repositories;

public class JobRepository(IMongoDatabase mongoDatabase) : IJobRepository
{
    public async Task<long> CompleteJobs(IEnumerable<Job> jobs, CancellationToken cancellationToken)
    {
        using var session = await mongoDatabase.Client.StartSessionAsync(null, cancellationToken);
        var updateResult = await session.WithTransactionAsync(async (sessionHandle, token) =>
        {
            var collection = mongoDatabase.GetCollection<Job>(Job.CollectionName);

            var filter = Builders<Job>.Filter.In(x => x.Id, jobs.Select(x => x.Id));
            var update = Builders<Job>.Update
                .Set(x => x.Status, JobStatus.Completed)
                .Unset(x => x.LockId)
                .Unset(x => x.LockedAt)
                .Unset(x => x.LockExpiresAt);

            return await collection.UpdateManyAsync(sessionHandle, filter, update, cancellationToken: token);
        }, null, cancellationToken);

        return updateResult.ModifiedCount;
    }
}