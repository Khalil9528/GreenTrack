using GreenTrack.Backend.Data;
using System.Collections.Generic;

namespace GreenTrack.Backend.Models
{
    public class Project
    {
        public int Id { get; set; }               // clé primaire
        public string Name { get; set; }          // nom du projet
        public string Url { get; set; }           // URL du repo
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Pipeline> Pipelines { get; set; } // 1 projet → N pipelines
    }
}
