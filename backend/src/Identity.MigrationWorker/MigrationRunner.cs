using System.Diagnostics;
using Identity.Data;
using Identity.MigrationWorker.OpenId;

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
            await using var scope = services.CreateAsyncScope();
            var seeder = scope.ServiceProvider.GetRequiredService<OpenIdSeeder>();
            await seeder.SeedAsync(stoppingToken);
            logger.LogInformation("OpenID scope and clients seeded");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration or seeding failed");
            activity?.AddException(ex);
            activity?.SetStatus(ActivityStatusCode.Error);
            Environment.ExitCode = 1;
        }
        lifetime.StopApplication();
    }
}
