using jms.DB.Entity;
using Microsoft.EntityFrameworkCore;

namespace jms.DB
{
    public class AppDbContext : DbContext
    {
        public DbSet<Memo> Memo { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=appdata.db");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
