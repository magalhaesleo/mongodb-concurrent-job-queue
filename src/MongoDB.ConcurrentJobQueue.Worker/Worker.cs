using MongoDB.ConcurrentJobQueue.Core.Abstractions;

namespace MongoDB.ConcurrentJobQueue.Worker;

public partial class Worker(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        long totalProcessed = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceScopeFactory.CreateScope();
            
            var jobFetcher = scope.ServiceProvider.GetRequiredService<IJobFetcher>();
            var jobProcessor = scope.ServiceProvider.GetRequiredService<IJobProcessor>();
            var jobs = await jobFetcher.FetchJobs(stoppingToken);

            if (jobs.Count != 0)
            {
                totalProcessed += await jobProcessor.Process(jobs, stoppingToken);
                LogTotalProcessed(totalProcessed);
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

    [LoggerMessage(LogLevel.Information, "Total processed {TotalProcessed}")]
    partial void LogTotalProcessed(long totalProcessed);
}
