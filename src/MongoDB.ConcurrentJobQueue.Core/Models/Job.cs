using MongoDB.Bson;

namespace MongoDB.ConcurrentJobQueue.Core.Models;

public class Job
{
    public const string CollectionName = "jobs";
    public ObjectId Id { get; set; }
    public required JobStatus Status { get; init; }
    public required string WorkerId { get; init; }
    public required ObjectId LockId { get; init; }
    public required DateTime LockedAt { get; init; }
    public required DateTime LockExpiresAt { get; init; }
}