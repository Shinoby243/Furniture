using Microsoft.EntityFrameworkCore;
using FurnitureShop.Server.Data;

namespace FurnitureShop.Tests
{
    public static class TestDbContextFactory
    {
        public static AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
    }
}