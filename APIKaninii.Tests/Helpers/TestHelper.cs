using APIKaninii.Data;
using Microsoft.EntityFrameworkCore;

namespace APIKaninii.Tests.Helpers
{
    public static class TestHelper
    {
        public static CharityDbContext GetInMemoryDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<CharityDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            var ctx = new CharityDbContext(options);
            ctx.Database.EnsureDeleted();
            ctx.Database.EnsureCreated();
            return ctx;
        }
    }
}
