using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Identity.Data;

internal sealed class HubDbFactory : IDesignTimeDbContextFactory<HubDbContext>
{
    public HubDbContext CreateDbContext(string[] args)
    {
        return new(new DbContextOptionsBuilder<HubDbContext>().UseNpgsql().Options);
    }
}
