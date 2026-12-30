using System.Diagnostics;
using MongoDB.ConcurrentJobQueue.Core.Abstractions;
using MongoDB.ConcurrentJobQueue.Core.Models;

namespace MongoDB.ConcurrentJobQueue.Worker;

public partial class Worker(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        long totalProcessed = 0;
        LogWorkerStarted();

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = serviceScopeFactory.CreateScope();
                var jobFetcher = scope.ServiceProvider.GetRequiredService<IJobFetcher>();
                var jobProcessor = scope.ServiceProvider.GetRequiredService<IJobProcessor>();
                
                var fetchStartedAt = Stopwatch.GetTimestamp();
                IReadOnlyList<Job> jobs;

                try
                {
                    jobs = await jobFetcher.FetchJobs(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    LogJobFetchFailed(exception);
                    throw;
                }

                var fetchDurationMs = Stopwatch.GetElapsedTime(fetchStartedAt).TotalMilliseconds;
                if (jobs.Count == 0)
                {
                    LogNoJobsFetched(fetchDurationMs);
                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }

                    continue;
                }

                LogJobsFetched(jobs.Count, fetchDurationMs);
                var processStartedAt = Stopwatch.GetTimestamp();
                try
                {
                    var processedCount = await jobProcessor.Process(jobs, stoppingToken);
                    totalProcessed += processedCount;
                    LogBatchProcessed(jobs.Count, processedCount, Stopwatch.GetElapsedTime(processStartedAt).TotalMilliseconds);
                    LogTotalProcessed(totalProcessed);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    LogJobProcessingFailed(jobs.Count, exception);
                    throw;
                }
            }
        }
        finally
        {
            LogWorkerStopped(totalProcessed);
        }
    }

    [LoggerMessage(LogLevel.Information, "Worker started")]
    partial void LogWorkerStarted();

    [LoggerMessage(LogLevel.Debug, "No jobs fetched; fetch completed in {FetchDurationMs} ms")]
    partial void LogNoJobsFetched(double fetchDurationMs);

    [LoggerMessage(LogLevel.Information, "Fetched {JobCount} jobs in {FetchDurationMs} ms")]
    partial void LogJobsFetched(int jobCount, double fetchDurationMs);

    [LoggerMessage(LogLevel.Information, "Processed batch: {JobCount} jobs fetched, {ProcessedCount} jobs completed in {ProcessDurationMs} ms")]
    partial void LogBatchProcessed(int jobCount, long processedCount, double processDurationMs);

    [LoggerMessage(LogLevel.Error, "Failed to fetch jobs")]
    partial void LogJobFetchFailed(Exception exception);

    [LoggerMessage(LogLevel.Error, "Failed to process batch of {JobCount} jobs")]
    partial void LogJobProcessingFailed(int jobCount, Exception exception);

    [LoggerMessage(LogLevel.Information, "Worker stopped after processing {TotalProcessed} jobs")]
    partial void LogWorkerStopped(long totalProcessed);

    [LoggerMessage(LogLevel.Information, "Total processed {TotalProcessed}")]
    partial void LogTotalProcessed(long totalProcessed);
}
