using System.Diagnostics;
using CoreApi.Accounts;

namespace CoreApi.MigrationWorker;

internal sealed class MigrationRunner(IServiceProvider services, IHostApplicationLifetime lifetime, ILogger<MigrationRunner> logger) : BackgroundService
{
    private const string Source = "CoreApi.MigrationWorker";
    private static readonly ActivitySource Telemetry = new(Source);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var activity = Telemetry.StartActivity("Migrate databases", ActivityKind.Internal);
        try
        {
            await services.MigrateAccountsDatabaseAsync(stoppingToken);
            logger.LogInformation("Migration succeeded");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration failed");
            activity?.AddException(ex);
            activity?.SetStatus(ActivityStatusCode.Error);
            Environment.ExitCode = 1;
        }
        lifetime.StopApplication();
    }
}
