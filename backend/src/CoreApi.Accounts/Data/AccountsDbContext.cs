using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace CoreApi.Accounts.Data;

internal sealed class AccountsDbContext(DbContextOptions<AccountsDbContext> options) : DbContext(options)
{
    internal const string Schema = "accounts";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
    }

    internal static void ConfigureNpgsql(NpgsqlDbContextOptionsBuilder builder)
    {
        builder.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schema);
    }
}
