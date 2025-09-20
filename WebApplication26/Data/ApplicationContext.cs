using Microsoft.EntityFrameworkCore;
using WebApplication26.Models;

namespace WebApplication26.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) 
            :base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Comment> Comments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Comment>()
                .Property(e => e.PostedDate)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
