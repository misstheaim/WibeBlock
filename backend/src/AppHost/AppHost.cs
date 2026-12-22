var builder = DistributedApplication.CreateBuilder(args);
var group = builder.Configuration["group"];

var postgres = builder.AddPostgres("postgres").WithHostPort(5432).WithDataVolume("wibeblock-postgres-data");

if (group is null or "coreapi" or "coreapi-platform" or "coreapi-platform-identity")
{
    var coreApiDb = postgres.AddDatabase("coreapi-db", "coreapi");
    var migrations = builder.AddDotnetProject("coreapi-migrations", "../CoreApi.MigrationWorker/CoreApi.MigrationWorker.csproj")
        .WithReference(coreApiDb)
        .WaitFor(coreApiDb);
    var coreApi = builder.AddDotnetProject("coreapi", "../CoreApi/CoreApi.csproj")
        .WithHttpHealthCheck("/health")
        .WithReference(coreApiDb)
        .WaitFor(coreApiDb)
        .WaitForCompletion(migrations);

    if (group is null or "coreapi-platform" or "coreapi-platform-identity")
    {
        builder.AddViteApp("platform", "../../../apps/platform")
            .WithPnpm()
            .WithEnvironment("API_BASE_URL", coreApi.GetEndpoint("https"))
            .WithEnvironment("API_MOCKS", "off")
            .WithEnvironment("NODE_OPTIONS", "--import ./instrumentation.ts");
    }
}

if (group is null or "identity" or "coreapi-platform-identity")
{
    var identityDb = postgres.AddDatabase("identity-db", "identity");
    var identityMigrations = builder.AddDotnetProject("identity-migrations", "../Identity.MigrationWorker/Identity.MigrationWorker.csproj")
        .WithReference(identityDb)
        .WaitFor(identityDb);
    var mailPit = builder.AddMailPit("mailpit");
    var identity = builder.AddDotnetProject("identity", "../Identity/Identity.csproj")
        .WithHttpHealthCheck("/health")
        .WithReference(identityDb)
        .WithReference(mailPit)
        .WaitFor(identityDb)
        .WaitFor(mailPit)
        .WaitForCompletion(identityMigrations);
    identity.WithEnvironment("OpenId__Issuer", identity.GetEndpoint("https"));
    builder.AddJavaScriptApp("identity-css", "../Identity", "watch")
        .WithPnpm(install: false)
        .WithParentRelationship(identity);
}

builder.Build().Run();
