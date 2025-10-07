using GreenTrack.Backend.Models;


namespace GreenTrack.Backend.Services
{
    public class OptimizationService
    {
        public List<List<string>> OptimisePipelineOrder(List<Pipeline> pipelines)
        {
            return pipelines
                .OrderBy(p => p.DurationMinutes)
                .Select ( p=> new List<string> {  p.Name })
                .ToList();
        }
    }
}
