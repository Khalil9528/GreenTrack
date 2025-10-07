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

        public int ProjectId { get; set; }
        // FK vers Project
        [JsonIgnore]
        public Project Project { get; set; }    // navigation
    }
}
