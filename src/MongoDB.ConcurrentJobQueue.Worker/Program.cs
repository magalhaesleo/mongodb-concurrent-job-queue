using MongoDB.ConcurrentJobQueue.Core.Abstractions;
using MongoDB.ConcurrentJobQueue.Core.Options;
using MongoDB.ConcurrentJobQueue.Mongo.Fetchers;
using MongoDB.ConcurrentJobQueue.Mongo.Repositories;
using MongoDB.Driver;

namespace MongoDB.ConcurrentJobQueue.Worker;

public static class Program
{
    private static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services.Configure<JobFetcherOptions>(builder.Configuration.GetSection("JobFetcher"));
        builder.Services.AddHostedService<Worker>();
        builder.Services.AddSingleton<IMongoDatabase>(_ =>
        {
            var connectionString = builder.Configuration.GetConnectionString("mongo");
            var mongoUrl = new MongoUrl(connectionString);
            var client = new MongoClient(mongoUrl);
            return client.GetDatabase(mongoUrl.DatabaseName);
        });
        builder.Services.AddScoped<IJobFetcher, BulkWriteJobFetcher>();
        builder.Services.AddScoped<IJobProcessor, JobProcessor>();
        builder.Services.AddScoped<IJobRepository, JobRepository>();

        var host = builder.Build();
        await host.RunAsync();
    }
}