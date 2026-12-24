using Identity.Data;
using OpenIddict.Abstractions;

namespace Identity.OpenId;

internal static class OpenIdServerExtensions
{
    public static IHostApplicationBuilder AddOpenIdServer(this IHostApplicationBuilder builder)
    {
        var issuer = builder.Configuration["OpenId:Issuer"];

        if (string.IsNullOrEmpty(issuer))
            throw new InvalidOperationException("Configuration for OpenId issuer is missing");

        var baseUri = new Uri(issuer);

        builder.Services.AddOpenIddict()
            .AddOpenIddictStores()
            .AddServer(options =>
            {
                options.SetIssuer(issuer);
                options.SetAuthorizationEndpointUris(new Uri(baseUri, "connect/authorize"));
                options.SetTokenEndpointUris(new Uri(baseUri, "connect/token"));
                options.SetJsonWebKeySetEndpointUris(new Uri(baseUri, ".well-known/jwks"));
                options.SetEndSessionEndpointUris(new Uri(baseUri, "connect/endsession"));
                options.SetRevocationEndpointUris(new Uri(baseUri, "connect/revoke"));

                options.AllowAuthorizationCodeFlow().RequireProofKeyForCodeExchange();
                options.AllowRefreshTokenFlow();
                options.RegisterScopes(OpenIddictConstants.Scopes.Email, OpenIddictConstants.Scopes.Profile, OpenIddictConstants.Scopes.OfflineAccess);
                options.SetAccessTokenLifetime(TimeSpan.FromMinutes(5));
                options.SetRefreshTokenLifetime(TimeSpan.FromDays(14));
                options.SetRefreshTokenReuseLeeway(TimeSpan.FromSeconds(30));
                options.DisableAccessTokenEncryption();
                options.UseAspNetCore()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableTokenEndpointPassthrough()
                    .EnableEndSessionEndpointPassthrough();

                if (builder.Environment.IsDevelopment())
                    options.AddDevelopmentEncryptionCertificate().AddDevelopmentSigningCertificate();
                else
                    throw new InvalidOperationException("No certificates are configured for this environment");
            });

        if (builder.Environment.IsDevelopment())
        {
            var origin = builder.Configuration["OpenId:ScalarOrigin"]
                ?? throw new InvalidOperationException("Configuration for the Scalar origin is missing");
            builder.Services.AddCors(options =>
                options.AddDefaultPolicy(policy =>
                    policy.WithOrigins(origin)
                        .AllowAnyHeader()
                        .WithMethods("POST")
                )
            );
        }

        return builder;
    }
}
