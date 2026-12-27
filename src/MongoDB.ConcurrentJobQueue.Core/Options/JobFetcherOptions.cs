namespace MongoDB.ConcurrentJobQueue.Core.Options;

public class JobFetcherOptions
{
    public int BatchSize { get; set; }
    public int LockExpirationIntervalInMinutes { get; set; }
}
