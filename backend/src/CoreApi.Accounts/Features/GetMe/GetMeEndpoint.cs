using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace CoreApi.Accounts.Features.GetMe;

internal static class GetMeEndpoint
{
    internal static RouteGroupBuilder MapGetMeEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/me", Handle).ProducesProblem(StatusCodes.Status501NotImplemented);
        return builder;
    }

    private static ProblemHttpResult Handle()
    {
        return TypedResults.Problem(title: "Not Implemented", detail: "Endpoint isn't implemented yet", statusCode: StatusCodes.Status501NotImplemented);
    }
}
