using MongoDB.ConcurrentJobQueue.Core.Abstractions;
using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Worker;

public class JobProcessor : IJobProcessor
{
    public Task Process(Job job, CancellationToken token)
    {
        throw new NotImplementedException();
    }
}