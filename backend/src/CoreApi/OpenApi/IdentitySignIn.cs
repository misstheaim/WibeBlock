using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace CoreApi.OpenApi;

internal static class IdentitySignIn
{
    private const string SchemeName = "OAuth2";

    public static OpenApiOptions AddIdentitySecurityScheme(this OpenApiOptions options, IdentitySettings settings)
    {
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            var scheme = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri(settings.Url, "connect/authorize"),
                        TokenUrl = new Uri(settings.Url, "connect/token"),
                        Scopes = new Dictionary<string, string>
                        {
                            ["openid"] = "Your user ID",
                            ["profile"] = "Your name",
                            ["email"] = "Your email address",
                            [settings.ApiScope] = "Call the WibeBlock Core API"
                        }
                    }
                }
            };
            document.AddComponent(SchemeName, scheme);
            document.Security ??= [];
            document.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(SchemeName, document)] = [settings.ApiScope]
            });

            return Task.CompletedTask;
        });
        return options;
    }

    public static ScalarOptions UseIdentitySignIn(this ScalarOptions options, IdentitySettings settings)
    {
        options.AddPreferredSecuritySchemes([SchemeName]);
        options.AddAuthorizationCodeFlow(SchemeName, flow =>
        {
            flow.WithClientId(settings.ScalarClientId)
                .WithSelectedScopes(["openid", "profile", "email", settings.ApiScope])
                .WithPkce(Pkce.Sha256)
                .WithCredentialsLocation(CredentialsLocation.Body)
                .WithRedirectUri(settings.ScalarRedirectUri);
        });
        return options;
    }
}
