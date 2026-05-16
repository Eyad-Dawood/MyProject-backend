using Microsoft.EntityFrameworkCore;
using MyProject.Infrastructure.Data;

namespace MyProject.Application.SubcutaneousTests.Common;

public static class CommonTestsFactory
{
    static public AppDbContext CreateDbContext(string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options, new NoOpMediator());
    }
}