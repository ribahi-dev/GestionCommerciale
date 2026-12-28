using Microsoft.EntityFrameworkCore;

namespace Web.Data
{
    public class MyDbContext : DbContext
    {
      
        public MyDbContext(
        DbContextOptions<MyDbContext> options)
        : base(options) { }

        public DbSet<Web.Entities.User> Users { get; set; }
        public DbSet<Web.Entities.Chat> Chat { get; set; }
        public DbSet<Web.Entities.Conversation> Conversations { get; set; }

    }
}
