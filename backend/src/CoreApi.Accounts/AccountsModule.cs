using CoreApi.Accounts.Features.GetMe;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace CoreApi.Accounts;

public static class AccountsModule
{
    public static IHostApplicationBuilder AddAccountsModule(this IHostApplicationBuilder builder)
    {
        return builder;
    }

    public static IEndpointRouteBuilder MapAccountsEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/accounts").WithTags("Accounts");
        group.MapGetMeEndpoint();
        return builder;
    }
}
