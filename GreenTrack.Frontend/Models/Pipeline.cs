using System.Text.Json.Serialization;

namespace GreenTrack.FrontEnd.Models
{
    public class Pipeline
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime RunDate { get; set; }
        public double DurationMinutes { get; set; }
        public double CarbonKg { get; set; }

        // <summary>
        /// Pourcentage moyen d’utilisation CPU durant la pipeline (sur 100).
        /// </summary>
        public double CpuUsage { get; set; }

        /// <summary>
        /// Quantité moyenne de mémoire utilisée durant la pipeline (en Mo).
        /// </summary>
        public double MemoryUsage { get; set; }

        public int ProjectId { get; set; }
        // FK vers Project
        [JsonIgnore]
        public Project Project { get; set; }    // navigation
    }
}
