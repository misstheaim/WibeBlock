using Identity.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.OpenId;

internal static class EndSessionEndpoint
{
    public static IEndpointRouteBuilder MapEndSessionEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("/connect/endsession", HandleAsync);
        return builder;
    }

    private static async Task<Results<SignOutHttpResult, RedirectHttpResult>> HandleAsync(HttpContext context, UserManager<User> userManager, SignInManager<User> signInManager, LinkGenerator linkGenerator)
    {
        var userId = userManager.GetUserId(context.User);

        if (userId is not null)
        {
            var result = await context.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            var subject = result.Principal?.GetClaim(Claims.Subject);

            if (subject != userId)
            {
                var path = linkGenerator.GetPathByPage(context, "/Account/SignOut", values: new { returnUrl = context.Request.GetEncodedPathAndQuery() })
                    ?? throw new InvalidOperationException("The signout page is missing");

                return TypedResults.LocalRedirect(path);
            }
            else
            {
                await signInManager.SignOutAsync();
            }
        }
        return TypedResults.SignOut(authenticationSchemes: [OpenIddictServerAspNetCoreDefaults.AuthenticationScheme], properties: new AuthenticationProperties { RedirectUri = "/" });
    }
}
