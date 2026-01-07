using Microsoft.EntityFrameworkCore;
using GreenTrack.Backend.Models;

namespace GreenTrack.Backend.Data
{
    /// <summary>
    /// Contexte de base de données principal pour l’application GreenTrack.
    /// Utilise Entity Framework Core pour interagir avec la base PostgreSQL.
    /// </summary>
    /// <remarks>
    /// Ce contexte gère deux entités principales :
    /// <list type="bullet">
    /// <item><description><see cref="Project"/> : représente un projet Git analysé.</description></item>
    /// <item><description><see cref="Pipeline"/> : représente une exécution de pipeline associée à un projet.</description></item>
    /// </list>
    /// </remarks>
    public class GreenTrackContext : DbContext
    {
        /// <summary>
        /// Constructeur par défaut, utilisé notamment lors des migrations ou des tests.
        /// </summary>
        public GreenTrackContext() { }

        /// <summary>
        /// Constructeur principal avec options injectées (pattern Dependency Injection).
        /// </summary>
        /// <param name="options">Options de configuration du contexte, typiquement injectées via <see cref="DbContextOptions"/>.</param>
        public GreenTrackContext(DbContextOptions<GreenTrackContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Configure la connexion à la base de données PostgreSQL si aucune configuration n’a été fournie.
        /// </summary>
        /// <param name="optionsBuilder">Objet <see cref="DbContextOptionsBuilder"/> servant à configurer EF Core.</param>
        /// <remarks>
        /// Si le contexte n’est pas encore configuré via l’injection de dépendances,
        /// cette méthode définit une chaîne de connexion par défaut vers la base <c>greentrack</c>.
        /// </remarks>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // 💡 Remplace cette chaîne par la tienne selon ton environnement
                optionsBuilder.UseNpgsql(
                    "Host=localhost;Port=5432;Database=greentrack;Username=postgres;Password=kha9lil.BKBG@"
                );
            }
        }

        /// <summary>
        /// Table des projets suivis par GreenTrack.
        /// </summary>
        public DbSet<Project> Projects { get; set; }

        /// <summary>
        /// Table des pipelines exécutées pour chaque projet.
        /// </summary>
        public DbSet<Pipeline> Pipelines { get; set; }

        /// <summary>
        /// Configure les propriétés et contraintes spécifiques des entités.
        /// </summary>
        /// <param name="modelBuilder">Constructeur du modèle Entity Framework Core.</param>
        /// <remarks>
        /// - Rend obligatoires les champs <c>Name</c> et <c>Url</c> pour les entités <see cref="Project"/>.
        /// - Peut être étendu pour ajouter des relations, index ou contraintes personnalisées.
        /// </remarks>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Project>()
                        .Property(p => p.Name)
                        .IsRequired();

            modelBuilder.Entity<Project>()
                        .Property(p => p.Url)
                        .IsRequired();

            // URL is unique - same URL = same project
            modelBuilder.Entity<Project>()
                        .HasIndex(p => p.Url)
                        .IsUnique();
        }
    }
}
