using MongoDB.ConcurrentJobQueue.Core.Abstractions;

namespace MongoDB.ConcurrentJobQueue.Worker;

public class Worker(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceScopeFactory.CreateScope();
            
            var jobFetcher = scope.ServiceProvider.GetRequiredService<IJobFetcher>();
            var jobProcessor = scope.ServiceProvider.GetRequiredService<IJobProcessor>();
            var jobs = await jobFetcher.FetchJobs(stoppingToken);

            if (jobs.Count != 0)
            {
                await Parallel.ForEachAsync(jobs, stoppingToken, async (job, token) =>
                {
                    await jobProcessor.Process(job, token);
                });
                continue;
            }
            
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}
