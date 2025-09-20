using Microsoft.EntityFrameworkCore;
using GreenTrack.Backend.Models;

namespace GreenTrack.Backend.Data
{
    public class GreenTrackContext : DbContext
    {
        public GreenTrackContext(DbContextOptions<GreenTrackContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Pipeline> Pipelines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Project>()
                        .Property(p => p.Name   )
                        .IsRequired();

            modelBuilder.Entity<Project>()
                        .Property(p => p.Url)
                        .IsRequired();
        }
    }
}
