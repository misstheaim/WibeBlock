using CoreApi.Accounts;
using CoreApi.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddAccountsModule();

var identitySettings = builder.Configuration.GetSection("Identity").Get<IdentitySettings>();

builder.Services.AddOpenApi(options =>
{
    if (identitySettings is not null)
        options.AddIdentitySecurityScheme(identitySettings);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        if (identitySettings is not null)
            options.UseIdentitySignIn(identitySettings);
    });
}

app.MapDefaultEndpoints();
app.MapAccountsEndpoints();

app.Run();
