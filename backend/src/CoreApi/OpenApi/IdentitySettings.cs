namespace CoreApi.OpenApi;

internal sealed record IdentitySettings(Uri Url, string ScalarClientId, string ApiScope, string ScalarRedirectUri);
