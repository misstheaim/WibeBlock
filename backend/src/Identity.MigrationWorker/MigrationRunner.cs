using System.Diagnostics;
using Identity.Data;

namespace Identity.MigrationWorker;

internal sealed class MigrationRunner(IServiceProvider services, IHostApplicationLifetime lifetime, ILogger<MigrationRunner> logger) : BackgroundService
{
    private const string Source = "Identity.MigrationWorker";
    private static readonly ActivitySource Telemetry = new(Source);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var activity = Telemetry.StartActivity("Migrate database", ActivityKind.Internal);
        try
        {
            await services.MigrateHubDatabaseAsync(stoppingToken);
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
