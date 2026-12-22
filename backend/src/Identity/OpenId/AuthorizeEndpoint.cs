using System.Security.Claims;
using Identity.Data;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.OpenId;

internal static class AuthorizeEndpoint
{
    public static IEndpointRouteBuilder MapAuthorizeEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("connect/authorize", HandleAsync).RequireAuthorization();
        return builder;
    }

    private static async Task<Results<SignInHttpResult, ChallengeHttpResult>> HandleAsync(HttpContext context, UserManager<User> userManager, IOpenIddictScopeManager scopeManager, CancellationToken cancellationToken)
    {
        var request = context.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request is missing");

        var user = await userManager.GetUserAsync(context.User);
        if (user is null)
            return TypedResults.Challenge();

        var identity = new ClaimsIdentity(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        identity.SetClaim(Claims.Subject, user.Id);
        identity.SetScopes(request.GetScopes());
        identity.SetResources(await scopeManager.ListResourcesAsync(identity.GetScopes(), cancellationToken).ToListAsync(cancellationToken));

        if (identity.HasScope(Scopes.Email))
        {
            identity.SetClaim(Claims.Email, user.Email);
            identity.SetClaim(Claims.EmailVerified, user.EmailConfirmed);
        }
        if (identity.HasScope(Scopes.Profile))
        {
            identity.SetClaim(Claims.Name, GetName(user));
        }

        identity.SetDestinations(SelectDestinations);

        return TypedResults.SignIn(new ClaimsPrincipal(identity), authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    private static IEnumerable<string> SelectDestinations(Claim claim)
    {
        return claim.Type switch
        {
            Claims.Email or Claims.Name => [Destinations.AccessToken, Destinations.IdentityToken],
            Claims.EmailVerified => [Destinations.IdentityToken],
            _ => []
        };
    }

    private static string? GetName(User user)
    {
        return user.Email?.Split("@")[0];
    }
}
