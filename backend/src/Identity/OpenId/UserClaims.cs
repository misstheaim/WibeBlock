using System.Security.Claims;
using Identity.Data;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.OpenId;

internal static class UserClaims
{
    public static void Apply(ClaimsIdentity identity, User user)
    {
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
