using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Identity.Data;

public static class HubModule
{
    private const string ConnectionName = "identity-db";
    public static IHostApplicationBuilder AddHubModule(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ConnectionName);
        if (connectionString is null)
            throw new InvalidOperationException($"Connection string '{ConnectionName}' is missing");
        builder.Services.AddDbContext<HubDbContext>(options =>
            options.UseNpgsql(connectionString));
        builder.EnrichNpgsqlDbContext<HubDbContext>();

        return builder;
    }

    public static async Task MigrateHubDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<HubDbContext>();
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(() => dbContext.Database.MigrateAsync(cancellationToken));
    }

    public static OpenIddictBuilder AddOpenIddictStores(this OpenIddictBuilder builder)
    {
        builder.AddCore(options =>
            options.UseEntityFrameworkCore().UseDbContext<HubDbContext>());
        return builder;
    }

    public static IdentityBuilder AddIdentityStore(this IdentityBuilder builder)
    {
        builder.AddEntityFrameworkStores<HubDbContext>();
        return builder;
    }

}
