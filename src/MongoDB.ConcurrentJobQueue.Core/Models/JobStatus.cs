namespace MongoDB.ConcurrentJobQueue.Core.Models;

public enum JobStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
}