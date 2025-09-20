using System.Diagnostics;
using LibGit2Sharp;
using GreenTrack.Backend.Data;
using GreenTrack.Backend.Models;

namespace GreenTrack.Backend.Services
{
    public class PipelineService
    {
        private readonly GreenTrackContext _context;

        public PipelineService(GreenTrackContext context)
        {
            _context = context;
        }

        public void AddProjectFromGit(string gitUrl)
        {
            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "ClonedProjects");
            Directory.CreateDirectory(basePath);

            string localPath = Path.Combine(basePath, Guid.NewGuid().ToString());


            // 1️⃣ Cloner le projet
            if (Directory.Exists(localPath))
                Directory.Delete(localPath, true);

            Repository.Clone(gitUrl, localPath);

            // 2️⃣ Créer le projet dans la DB
            var project = new Project
            {
                Name = Path.GetFileNameWithoutExtension(gitUrl),
                Url = gitUrl,
                CreatedAt = DateTime.UtcNow
            };
            _context.Projects.Add(project);
            _context.SaveChanges();

            // 3️⃣ Détecter tous les pipelines
            var pipelines = DetectPipelines(localPath);

            foreach (var pipelinePath in pipelines)
            {
                // 4️⃣ Exécuter le pipeline et mesurer durée
                var stopwatch = new Stopwatch();
                stopwatch.Start();

                string output = RunPipelineDocker(pipelinePath);

                stopwatch.Stop();
                double durationMinutes = stopwatch.Elapsed.TotalMinutes;

                // 5️⃣ Calculer la consommation carbone
                double powerWatts = 100;           // puissance estimée du serveur
                double carbonPerKwh = 0.233;       // kgCO2/kWh
                double energyKwh = (powerWatts * durationMinutes / 60) / 1000;
                double carbonKg = energyKwh * carbonPerKwh;

                // 6️⃣ Stocker la pipeline dans la DB
                var pipeline = new Pipeline
                {
                    Name = Path.GetFileNameWithoutExtension(pipelinePath),
                    DurationMinutes = durationMinutes,
                    CarbonKg = carbonKg,
                    ProjectId = project.Id,
                    RunDate = DateTime.UtcNow
                };
                _context.Pipelines.Add(pipeline);
            }

            _context.SaveChanges();
        }

        // Méthode pour détecter les pipelines (ex: tous les fichiers .cpp ou scripts principaux)
        private List<string> DetectPipelines(string projectPath)
        {
            // Exemple simple : tous les fichiers .cpp à la racine ou dans src/
            var cppFiles = Directory.GetFiles(projectPath, "*.cpp", SearchOption.AllDirectories).ToList();
            return cppFiles;
        }

        // Exécuter une pipeline dans Docker
        private string RunPipelineDocker(string pipelinePath)
        {
            string projectDir = Path.GetDirectoryName(pipelinePath);

            // Docker build
            var build = new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = $"build -t greentrack-temp {projectDir}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            var processBuild = Process.Start(build);
            processBuild.WaitForExit();

            // Docker run
            var run = new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = $"run --rm greentrack-temp",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            var processRun = Process.Start(run);
            using var reader = processRun.StandardOutput;
            string output = reader.ReadToEnd();
            processRun.WaitForExit();

            return output;
        }
    }
}
