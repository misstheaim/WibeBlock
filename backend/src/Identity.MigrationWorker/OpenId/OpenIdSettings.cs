namespace Identity.MigrationWorker.OpenId;

internal sealed record ApiScopeSettings(string Name, string Resource, string DisplayName);

internal sealed record ScalarClientSettings(string ClientId, string DisplayName, Uri RedirectUri);

internal sealed record OpenIdSettings(ApiScopeSettings CoreApiScope, ScalarClientSettings? Scalar = null);
