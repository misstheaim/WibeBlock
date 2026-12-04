using CoreApi.Accounts.Data;
using CoreApi.Accounts.Features.GetMe;
using CoreApi.Accounts.Features.GetStatus;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CoreApi.Accounts;

public static class AccountsModule
{
    private const string ConnectionName = "coreapi-db";

    public static IHostApplicationBuilder AddAccountsModule(this IHostApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AccountsDbContext>(options =>
        {
            var connectionString = builder.Configuration.GetConnectionString(ConnectionName);
            if (connectionString is null)
                throw new InvalidOperationException($"Connection string '{ConnectionName}' is missing");

            options.UseNpgsql(
                connectionString,
                AccountsDbContext.ConfigureNpgsql
            );
        });
        builder.EnrichNpgsqlDbContext<AccountsDbContext>();
        return builder;
    }

    public static IEndpointRouteBuilder MapAccountsEndpoints(this IEndpointRouteBuilder builder)
    {
        var environment = builder.ServiceProvider.GetRequiredService<IHostEnvironment>();
        var group = builder.MapGroup("/accounts").WithTags("Accounts");
        group.MapGetMeEndpoint();
        if (environment.IsDevelopment())
            group.MapGetStatusEndpoint();
        return builder;
    }

    public static async Task MigrateAccountsDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<AccountsDbContext>();
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(() => dbContext.Database.MigrateAsync(cancellationToken));
    }
}
