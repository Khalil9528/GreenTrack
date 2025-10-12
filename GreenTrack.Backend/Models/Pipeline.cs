using System.Text.Json.Serialization;

namespace GreenTrack.Backend.Models
{
    /// <summary>
    /// Représente une exécution de pipeline associée à un projet dans GreenTrack.
    /// Chaque pipeline correspond à une série de tâches exécutées (build, test, déploiement…)
    /// dont la durée et l’empreinte carbone sont enregistrées.
    /// </summary>
    public class Pipeline
    {
        /// <summary>
        /// Identifiant unique de la pipeline (clé primaire).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom de la pipeline (souvent dérivé du fichier YAML exécuté).
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Date et heure d’exécution de la pipeline (UTC).
        /// </summary>
        public DateTime RunDate { get; set; }

        /// <summary>
        /// Durée totale d’exécution de la pipeline en minutes.
        /// </summary>
        public double DurationMinutes { get; set; }

        // <summary>
        /// Pourcentage moyen d’utilisation CPU durant la pipeline (sur 100).
        /// </summary>
        public double CpuUsage { get; set; }

        /// <summary>
        /// Quantité moyenne de mémoire utilisée durant la pipeline (en Mo).
        /// </summary>
        public double MemoryUsage { get; set; }

        /// <summary>
        /// Estimation de l’empreinte carbone générée par cette exécution (en kilogrammes de CO₂).
        /// </summary>
        /// <remarks>
        /// Calculée à partir de la consommation énergétique CPU/mémoire collectée via Prometheus.
        /// </remarks>
        public double CarbonKg { get; set; }

        /// <summary>
        /// Identifiant du projet auquel cette pipeline appartient.
        /// </summary>
        public int ProjectId { get; set; }

        /// <summary>
        /// Référence de navigation vers le projet parent.
        /// </summary>
        /// <remarks>
        /// La propriété est ignorée lors de la sérialisation JSON pour éviter les boucles de références.
        /// </remarks>
        [JsonIgnore]
        public Project Project { get; set; }
    }
}
