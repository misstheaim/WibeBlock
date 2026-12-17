using System.Data.Common;
using Identity.Data;
using Microsoft.AspNetCore.Identity;

namespace Identity.Email;

internal static class EmailExtensions
{
    private const string ConnectionName = "mailpit";

    public static IHostApplicationBuilder AddEmail(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ConnectionName);
        if (connectionString is null)
            throw new InvalidOperationException($"Connection string '{ConnectionName}' is missing");

        var parsedConnectionString = new DbConnectionStringBuilder { ConnectionString = connectionString };
        var endpoint = new Uri((string)parsedConnectionString["Endpoint"]);

        var senderName = builder.Configuration["Email:FromName"] ?? "";
        var senderAddress = builder.Configuration["Email:FromAddress"];
        if (string.IsNullOrWhiteSpace(senderAddress))
            throw new InvalidOperationException("Email:FromAddress is not configured");

        builder.Services.Configure<EmailOptions>(options =>
        {
            options.SmtpHost = endpoint.Host;
            options.SmtpPort = endpoint.Port;
            options.FromName = senderName;
            options.FromAddress = senderAddress;
        });

        builder.Services.AddSingleton<SmtpMailer>();
        builder.Services.AddSingleton<IAccountNotices, AccountNotices>();
        builder.Services.AddSingleton<IEmailSender<User>, AccountEmailSender>();
        builder.Services.AddScoped<ConfirmationLinkSender>();
        return builder;
    }
}
