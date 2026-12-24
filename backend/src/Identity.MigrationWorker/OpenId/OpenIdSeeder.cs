using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.MigrationWorker.OpenId;

internal sealed class OpenIdSeeder(IOpenIddictScopeManager scopeManager, IOpenIddictApplicationManager applicationManager, OpenIdSettings settings)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedCoreApiScopeAsync(cancellationToken);
        await SeedScalarClientAsync(cancellationToken);
        await SeedPlatformClientAsync(cancellationToken);
    }

    private async Task SeedCoreApiScopeAsync(CancellationToken cancellationToken)
    {
        var descriptor = new OpenIddictScopeDescriptor
        {
            Name = settings.CoreApiScope.Name,
            DisplayName = settings.CoreApiScope.DisplayName,
            Resources = { settings.CoreApiScope.Resource }
        };

        var scope = await scopeManager.FindByNameAsync(settings.CoreApiScope.Name, cancellationToken);

        if (scope is null)
            await scopeManager.CreateAsync(descriptor, cancellationToken);
        else
            await scopeManager.UpdateAsync(scope, descriptor, cancellationToken);
    }

    private async Task SeedScalarClientAsync(CancellationToken cancellationToken)
    {
        var scalar = settings.Scalar;
        if (scalar is null)
            return;

        var descriptor = new OpenIddictApplicationDescriptor()
        {
            ClientId = scalar.ClientId,
            DisplayName = scalar.DisplayName,
            ClientType = ClientTypes.Public,
            ConsentType = ConsentTypes.Implicit,
            RedirectUris = { scalar.RedirectUri },
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.ResponseTypes.Code,
                Permissions.Scopes.Email,
                Permissions.Scopes.Profile,
                Permissions.Prefixes.Scope + settings.CoreApiScope.Name
            }
        };

        var client = await applicationManager.FindByClientIdAsync(scalar.ClientId, cancellationToken);

        if (client is null)
            await applicationManager.CreateAsync(descriptor, cancellationToken);
        else
            await applicationManager.UpdateAsync(client, descriptor, cancellationToken);

    }

    private async Task SeedPlatformClientAsync(CancellationToken cancellationToken)
    {
        var platform = settings.Platform;
        if (platform is null)
            return;

        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = platform.ClientId,
            DisplayName = platform.DisplayName,
            ClientType = ClientTypes.Confidential,
            ClientSecret = platform.ClientSecret,
            ConsentType = ConsentTypes.Implicit,
            RedirectUris = { platform.RedirectUri },
            PostLogoutRedirectUris = { platform.PostLogoutRedirectUri },
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.ResponseTypes.Code,
                Permissions.Scopes.Email,
                Permissions.Scopes.Profile,
                Permissions.Prefixes.Scope + settings.CoreApiScope.Name,
                Permissions.Endpoints.EndSession,
                Permissions.Endpoints.Revocation,
                Permissions.GrantTypes.RefreshToken

            }
        };

        var client = await applicationManager.FindByClientIdAsync(platform.ClientId, cancellationToken);

        if (client is null)
            await applicationManager.CreateAsync(descriptor, cancellationToken);
        else
            await applicationManager.UpdateAsync(client, descriptor, cancellationToken);
    }
}
