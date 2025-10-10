using Microsoft.EntityFrameworkCore;
using GreenTrack.Backend.Models;

namespace GreenTrack.Backend.Data
{
    public class GreenTrackContext : DbContext
    {
        public GreenTrackContext() { }
        public GreenTrackContext(DbContextOptions<GreenTrackContext> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Remplace la chaîne de connexion ci-dessous par la tienne
                optionsBuilder.UseNpgsql(
                    "Host=localhost;Port=5432;Database=greentrack;Username=postgres;Password=kha9lil.BKBG@"
                );
            }
        }


        public DbSet<Project> Projects { get; set; }
        public DbSet<Pipeline> Pipelines { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Project>()
                        .Property(p => p.Name)
                        .IsRequired();

            modelBuilder.Entity<Project>()
                        .Property(p => p.Url)
                        .IsRequired();
        }
    }
}
