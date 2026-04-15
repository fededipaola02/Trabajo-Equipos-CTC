using CreativeIdeasApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CreativeIdeasApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Team> Teams { get; set; } = null!;
        public DbSet<Idea> Ideas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Idea>()
                .HasOne(i => i.Team)
                .WithMany(t => t.Ideas)
                .HasForeignKey(i => i.TeamId);
        }
    }
}
