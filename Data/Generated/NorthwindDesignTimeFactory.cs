using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NorthwindEfDesktop.Data.Generated;

public sealed class NorthwindDesignTimeFactory : IDesignTimeDbContextFactory<NorthwindGeneratedContext>
{
    public NorthwindGeneratedContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<NorthwindGeneratedContext>()
            .UseMySQL("Server=127.0.0.1;Database=northwind_ef_practice;User=root;")
            .Options;
        return new NorthwindGeneratedContext(options);
    }
}
