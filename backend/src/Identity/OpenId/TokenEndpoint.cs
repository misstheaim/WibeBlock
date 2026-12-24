using System.Security.Claims;
using Identity.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.OpenId;

internal static class TokenEndpoint
{
    public static IEndpointRouteBuilder MapTokenEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapPost("/connect/token", HandleAsync);
        return builder;
    }

    private static async Task<Results<SignInHttpResult, ForbidHttpResult>> HandleAsync(HttpContext context, UserManager<User> userManager, SignInManager<User> signInManager)
    {
        var result = await context.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        var principal = result.Principal
            ?? throw new InvalidOperationException("The token request has no user");

        var userId = principal.GetClaim(Claims.Subject);

        var user = userId is null ? null : await userManager.FindByIdAsync(userId);
        if (user is null || !await signInManager.CanSignInAsync(user))
            return Refuse("The user can no longer sign in.");

        var identity = new ClaimsIdentity(principal.Claims, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        UserClaims.Apply(identity, user);

        return TypedResults.SignIn(new ClaimsPrincipal(identity), authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    private static ForbidHttpResult Refuse(string message)
    {
        return TypedResults.Forbid(properties: new AuthenticationProperties(new Dictionary<string, string?>
        {
            [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
            [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = message
        }), authenticationSchemes: [OpenIddictServerAspNetCoreDefaults.AuthenticationScheme]);
    }
}
