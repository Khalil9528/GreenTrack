using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GreenTrack.Backend.Models
{
    /// <summary>
    /// Représente un projet suivi par GreenTrack.
    /// Chaque projet correspond à un dépôt Git analysé et contient
    /// un historique de pipelines exécutées.
    /// </summary>
    public class Project
    {
        /// <summary>
        /// Identifiant unique du projet (clé primaire dans la base).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom du projet, généralement dérivé du nom du dépôt Git.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// URL complète du dépôt Git associé au projet.
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Date et heure de création de l’enregistrement du projet (UTC).
        /// </summary>
        /// <remarks>
        /// Ce champ est initialisé automatiquement lors de l’ajout du projet à la base.
        /// </remarks>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Liste des pipelines exécutées pour ce projet.
        /// </summary>
        /// <remarks>
        /// Relation un-à-plusieurs : un projet peut avoir plusieurs exécutions de pipeline.
        /// </remarks>
        public ICollection<Pipeline> Pipelines { get; set; }
    }
}
