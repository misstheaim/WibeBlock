using CoreApi.Accounts.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace CoreApi.Accounts.Features.GetStatus;

internal sealed record AccountsStatusResponse(IEnumerable<string> AppliedMigrations, IEnumerable<string> PendingMigrations);

internal static class GetStatusEndpoint
{
    internal static RouteGroupBuilder MapGetStatusEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/status", Handle);
        return builder;
    }

    private static async Task<Ok<AccountsStatusResponse>> Handle(AccountsDbContext dbContext, CancellationToken cancellationToken)
    {
        var applied = await dbContext.Database.GetAppliedMigrationsAsync(cancellationToken);
        var pending = await dbContext.Database.GetPendingMigrationsAsync(cancellationToken);

        return TypedResults.Ok(new AccountsStatusResponse(applied, pending));
    }
}
