using Microsoft.EntityFrameworkCore;

namespace Web.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext()
            { }
        public MyDbContext(
        DbContextOptions<MyDbContext> options)
        : base(options) { }

        public DbSet<Web.Entities.User> Users { get; set; }


    }
}
