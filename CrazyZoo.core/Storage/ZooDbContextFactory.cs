using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrazyZoo.Core.Storage;

public class ZooDbContextFactory
    : IDesignTimeDbContextFactory<ZooDbContext>
{
    public ZooDbContext CreateDbContext(string[] args)
    {
        const string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;" +
            "Database=CrazyZooEF;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<ZooDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ZooDbContext(options);
    }
}