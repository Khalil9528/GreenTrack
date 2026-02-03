using System.Diagnostics;
using LibGit2Sharp;
using GreenTrack.Backend.Data;
using GreenTrack.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Docker.DotNet.Models;

namespace GreenTrack.Backend.Services
{
    /// <summary>
    /// Service principal de gestion des pipelines dans GreenTrack.
    /// Ce service :
    /// - Clone des dépôts Git
    /// - Compare les versions locales et distantes
    /// - Détecte et exécute les pipelines Docker
    /// - Mesure la durée d’exécution, la consommation énergétique et carbone
    /// - Enregistre les résultats dans la base de données via EF Core
    /// </summary>
    public class PipelineService
    {
        private readonly IDbContextFactory<GreenTrackContext> _contextFactory;
        private readonly PrometheusService _prom;
        private readonly DockerService _docker;
        private readonly CarbonCalculationService _carbon;

        /// <summary>
        /// Initialise une nouvelle instance du service <see cref="PipelineService"/>.
        /// </summary>
        /// <param name="contextFactory">Fabrique permettant de créer des contextes EF Core thread-safe.</param>
        /// <param name="prom">Service Prometheus pour la collecte des métriques système.</param>
        public PipelineService(IDbContextFactory<GreenTrackContext> contextFactory, PrometheusService prom)
        {
            _contextFactory = contextFactory;
            _prom = prom;
            _docker = new DockerService(prom);
            _carbon = new CarbonCalculationService();
        }
        

        /// <summary>
        /// Clone un dépôt Git, compare les versions, et exécute les pipelines si des changements sont détectés.
        /// </summary>
        /// <param name="gitUrl">URL du dépôt Git à cloner et analyser.</param>
        public async Task AddProjectFromGitAsync(string gitUrl)
        {
            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "ClonedProjects");
            Directory.CreateDirectory(basePath);

            string repoName = Path.GetFileNameWithoutExtension(gitUrl.TrimEnd('/'));
            string oldRepoPath = Path.Combine(basePath, repoName);
            string newRepoPath = Path.Combine(basePath, repoName + "_new");

            // 🧹 Supprime l'ancien dossier "_new" s’il reste
            if (Directory.Exists(newRepoPath))
                TryDeleteFolder(newRepoPath);

            // 1️⃣ Clonage du dépôt distant
            try
            {
                Console.WriteLine($"Clonage du dépôt {gitUrl} vers {newRepoPath}...");
                Repository.Clone(gitUrl, newRepoPath);
                Console.WriteLine("Clonage terminé !");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur clonage Git : {ex.Message}");
                return;
            }

            bool mustRunPipeline = false;

            // 2️⃣ Comparaison entre l’ancien et le nouveau dépôt
            if (Directory.Exists(oldRepoPath))
            {
                Console.WriteLine($"Comparaison avec la version précédente dans {oldRepoPath}...");
                bool hasChanges = CompareRepositories(oldRepoPath, newRepoPath);

                if (hasChanges)
                {
                    Console.WriteLine("Changements détectés — exécution de la pipeline !");

                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    TryDeleteFolder(oldRepoPath);

                    if (Directory.Exists(oldRepoPath))
                    {
                        string backupPath = oldRepoPath + "_old_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        Directory.Move(oldRepoPath, backupPath);
                        Console.WriteLine($"Ancienne version renommée en {backupPath}");
                    }

                    Directory.Move(newRepoPath, oldRepoPath);
                    mustRunPipeline = true;
                }
                else
                {
                    Console.WriteLine("Aucun changement détecté — pipeline ignorée.");
                    TryDeleteFolder(newRepoPath);
                }
            }
            else
            {
                Console.WriteLine("Premier clonage — exécution de la pipeline !");
                Directory.Move(newRepoPath, oldRepoPath);
                mustRunPipeline = true;
            }


            if (mustRunPipeline)
            {
                
                Console.WriteLine($"📂 Projet cloné dans : {repoName}");
                Console.WriteLine($"📁 Contenu du dossier cloné :");

                foreach (var file in Directory.GetFiles(basePath))
                {
                    Console.WriteLine($"   - {Path.GetFileName(file)}");
                }
                await _docker.InitializeAsync();
                await ExecutePipelinesAsync(gitUrl, repoName, oldRepoPath);
            }
        }

        /// <summary>
        /// Compare deux dépôts Git locaux et détecte les fichiers ajoutés, supprimés ou modifiés.
        /// </summary>
        /// <param name="repoPath1">Chemin de la version précédente.</param>
        /// <param name="repoPath2">Chemin de la nouvelle version.</param>
        /// <returns>True si des changements significatifs sont détectés, sinon False.</returns>
        private bool CompareRepositories(string repoPath1, string repoPath2)
        {
            Console.WriteLine("📊 Analyse des différences entre les deux dossiers...");

            var files1 = EnumerateFilesSkippingGit(repoPath1).ToList();
            var files2 = EnumerateFilesSkippingGit(repoPath2).ToList();

            var rel1 = files1.Select(f => Path.GetRelativePath(repoPath1, f)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var rel2 = files2.Select(f => Path.GetRelativePath(repoPath2, f)).ToHashSet(StringComparer.OrdinalIgnoreCase);

            bool hasChanges = false;

            foreach (var r in rel1.Except(rel2))
            {
                Console.WriteLine($"🟥 Fichier supprimé : {r}");
                hasChanges = true;
            }

            foreach (var r in rel2.Except(rel1))
            {
                Console.WriteLine($"🟩 Fichier ajouté : {r}");
                hasChanges = true;
            }

            foreach (var r in rel1.Intersect(rel2))
            {
                var f1 = Path.Combine(repoPath1, r);
                var f2 = Path.Combine(repoPath2, r);

                if (!FilesEqual(f1, f2))
                {
                    var ext = Path.GetExtension(r).ToLowerInvariant();
                    if (ext is ".cpp" or ".cs" or ".py" or ".java" or ".yml" or ".yaml")
                    {
                        Console.WriteLine($"🟨 Fichier modifié : {r}");
                        hasChanges = true;
                    }
                }
            }

            if (!hasChanges)
            {
                Console.WriteLine("✅ Aucun changement significatif détecté.");
            }

            return hasChanges;
        }

        /// <summary>
        /// Énumère récursivement les fichiers d’un répertoire, en ignorant les sous-dossiers ".git".
        /// </summary>
        private static IEnumerable<string> EnumerateFilesSkippingGit(string root)
        {
            var stack = new Stack<string>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                var dir = stack.Pop();
                IEnumerable<string> subdirs;
                try { subdirs = Directory.EnumerateDirectories(dir); }
                catch { continue; }

                foreach (var sd in subdirs)
                {
                    var name = Path.GetFileName(sd);
                    if (string.Equals(name, ".git", StringComparison.OrdinalIgnoreCase)) continue;
                    stack.Push(sd);
                }

                IEnumerable<string> files;
                try { files = Directory.EnumerateFiles(dir); }
                catch { continue; }

                foreach (var f in files)
                    yield return f;
            }
        }

        /// <summary>
        /// Compare deux fichiers binaire par blocs pour vérifier s’ils sont identiques.
        /// </summary>
        private static bool FilesEqual(string path1, string path2)
        {
            var fi1 = new FileInfo(path1);
            var fi2 = new FileInfo(path2);
            if (!fi1.Exists || !fi2.Exists) return false;
            if (fi1.Length != fi2.Length) return false;

            const int BUFSZ = 81920;
            var buf1 = new byte[BUFSZ];
            var buf2 = new byte[BUFSZ];

            using var s1 = new FileStream(path1, FileMode.Open, FileAccess.Read);
            using var s2 = new FileStream(path2, FileMode.Open, FileAccess.Read);

            while (true)
            {
                int n1 = s1.Read(buf1, 0, BUFSZ);
                int n2 = s2.Read(buf2, 0, BUFSZ);
                if (n1 != n2) return false;
                if (n1 == 0) break;
                for (int i = 0; i < n1; i++)
                    if (buf1[i] != buf2[i]) return false;
            }
            return true;
        }

        /// <summary>
        /// Exécute les pipelines YAML détectées, calcule durée et empreinte carbone, puis enregistre en base.
        /// </summary>
        private async Task ExecutePipelinesAsync(string gitUrl, string repoName, string repoPath)
        {
            int projectId;
            await using (var context = await _contextFactory.CreateDbContextAsync())
            {
                // Check if project already exists by URL
                var existingProject = await context.Projects
                    .FirstOrDefaultAsync(p => p.Url == gitUrl);
                
                if (existingProject != null)
                {
                    // Reuse existing project
                    projectId = existingProject.Id;
                    Console.WriteLine($"📌 Projet existant trouvé : ID={projectId}, URL={gitUrl}");
                }
                else
                {
                    // Create new project
                    var project = new Project
                    {
                        Name = repoName,
                        Url = gitUrl,
                        CreatedAt = DateTime.UtcNow
                    };
                    context.Projects.Add(project);
                    await context.SaveChangesAsync();
                    projectId = project.Id;
                    Console.WriteLine($"📌 Nouveau projet créé : ID={projectId}, URL={gitUrl}");
                }
            }

            var pipelines = DetectPipelines(repoPath);
            if (pipelines.Count == 0)
            {
                Console.WriteLine("⚠️ Aucune pipeline YAML trouvée, rien à exécuter.");
                return;
            }

            var pipelineResults = new List<Pipeline>();

            foreach (var pipelinePath in pipelines)
            {
                /*var stopwatch = new Stopwatch();
                stopwatch.Start();

                string output = RunPipelineDocker(pipelinePath);

                stopwatch.Stop();

                double durationMinutes = stopwatch.Elapsed.TotalMinutes;
                string containerName = "greentrack-api";

                double cpuCores = await _prom.QueryCpuCoresAsync(containerName);
                double memBytes = await _prom.QueryMemoryBytesAsync(containerName);

                double cpuWatts = cpuCores * 65.0;
                double memWatts = (memBytes / (1024.0 * 1024.0 * 1024.0)) * 3.0;
                double totalWatts = cpuWatts + memWatts;

                double durationHours = durationMinutes / 60.0;
                double energyKwh = (totalWatts * durationHours) / 1000.0;
                double carbonKg = energyKwh * 0.233;*/
                var stopwatch = new Stopwatch();
                stopwatch.Start();
                Console.WriteLine($"🚀 Exécution de la pipeline : {pipelinePath}");
                var metrics = await _docker.RunRealPipelineAsync(pipelinePath);
                stopwatch.Stop();
                
                double cpuCores = metrics[1];
                double memBytes = metrics[2];
                double durationMinutes = metrics[0]; // Use duration from Docker execution
                
                // Skip pipelines with no jobs (all metrics are 0)
                if (durationMinutes == 0 && cpuCores == 0 && memBytes == 0)
                {
                    Console.WriteLine($"⏭️ Pipeline '{Path.GetFileName(pipelinePath)}' ignorée (aucun job exécutable détecté)");
                    continue;
                }
                
                // Calculate carbon using improved model
                var carbonBreakdown = _carbon.CalculateWithBreakdown(
                    cpuCores: cpuCores,
                    memoryBytes: memBytes,
                    durationMinutes: durationMinutes,
                    region: "cloud"
                );
                
                double carbonKg = carbonBreakdown.TotalCarbonKg;
                double cpuWatts = carbonBreakdown.CpuWatts;
                double memWatts = carbonBreakdown.MemoryWatts;
                
                Console.WriteLine($"✅ Pipeline '{Path.GetFileName(pipelinePath)}' terminée:");
                Console.WriteLine($"   Duration: {durationMinutes:F2} min");
                Console.WriteLine($"   CPU: {cpuCores:F2} cores ({cpuWatts:F2}W)");
                Console.WriteLine($"   RAM: {memBytes / 1e6:F2} MB ({memWatts:F2}W)");
                Console.WriteLine($"   Energy: {carbonBreakdown.EnergyKwh:F6} kWh");
                Console.WriteLine($"   CO2: {carbonKg:F6} kg (operational: {carbonBreakdown.OperationalCarbonKg:F6}, embodied: {carbonBreakdown.EmbodiedCarbonKg:F6})");


                pipelineResults.Add(new Pipeline
                {
                    Name = Path.GetFileNameWithoutExtension(pipelinePath),
                    DurationMinutes = durationMinutes,
                    CarbonKg = carbonKg,
                    ProjectId = projectId,
                    RunDate = DateTime.UtcNow, 
                    CpuUsage = cpuWatts,
                    MemoryUsage = memWatts ,
                });
            }

            await using (var context = await _contextFactory.CreateDbContextAsync())
            {
                context.Pipelines.AddRange(pipelineResults);
                await context.SaveChangesAsync();
            }

            Console.WriteLine($"✅ {pipelineResults.Count} pipelines enregistrées en base !");
        }

        /// <summary>
        /// Exécute une pipeline Docker via la commande CLI Docker Compose.
        /// </summary>
        private string RunPipelineDocker(string pipelinePath)
        {
            string projectDir = Path.GetDirectoryName(pipelinePath);

            var run = new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = $"compose -f \"{pipelinePath}\" up --build",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            var process = Process.Start(run);
            using var reader = process.StandardOutput;
            string output = reader.ReadToEnd();
            process.WaitForExit();

            return output;
        }

        /// <summary>
        /// Détecte tous les fichiers YAML (.yml ou .yaml) pour identifier les pipelines du projet.
        /// </summary>
        private List<string> DetectPipelines(string projectPath)
        {
            var pipelines = new List<string>();
            
            // Fichiers de pipeline CI connus
            var ciFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".gitlab-ci.yml",
                ".gitlab-ci.yaml",
                ".github/workflows",  // GitHub Actions (dossier)
                "Jenkinsfile",
                ".travis.yml",
                ".circleci/config.yml",
                "azure-pipelines.yml",
                "bitbucket-pipelines.yml"
            };
            
            // Chercher .gitlab-ci.yml à la racine
            var gitlabCi = Path.Combine(projectPath, ".gitlab-ci.yml");
            if (File.Exists(gitlabCi))
            {
                pipelines.Add(gitlabCi);
                Console.WriteLine($"   ✅ Pipeline détectée: .gitlab-ci.yml");
            }
            
            var gitlabCiYaml = Path.Combine(projectPath, ".gitlab-ci.yaml");
            if (File.Exists(gitlabCiYaml))
            {
                pipelines.Add(gitlabCiYaml);
                Console.WriteLine($"   ✅ Pipeline détectée: .gitlab-ci.yaml");
            }
            
            // Chercher GitHub Actions
            var githubWorkflows = Path.Combine(projectPath, ".github", "workflows");
            if (Directory.Exists(githubWorkflows))
            {
                foreach (var workflow in Directory.GetFiles(githubWorkflows, "*.yml"))
                {
                    pipelines.Add(workflow);
                    Console.WriteLine($"   ✅ Pipeline détectée: .github/workflows/{Path.GetFileName(workflow)}");
                }
                foreach (var workflow in Directory.GetFiles(githubWorkflows, "*.yaml"))
                {
                    pipelines.Add(workflow);
                    Console.WriteLine($"   ✅ Pipeline détectée: .github/workflows/{Path.GetFileName(workflow)}");
                }
            }
            
            // Autres CI (Travis, CircleCI, Azure, etc.)
            var travisCi = Path.Combine(projectPath, ".travis.yml");
            if (File.Exists(travisCi))
            {
                pipelines.Add(travisCi);
                Console.WriteLine($"   ✅ Pipeline détectée: .travis.yml");
            }
            
            var circleCi = Path.Combine(projectPath, ".circleci", "config.yml");
            if (File.Exists(circleCi))
            {
                pipelines.Add(circleCi);
                Console.WriteLine($"   ✅ Pipeline détectée: .circleci/config.yml");
            }
            
            var azurePipelines = Path.Combine(projectPath, "azure-pipelines.yml");
            if (File.Exists(azurePipelines))
            {
                pipelines.Add(azurePipelines);
                Console.WriteLine($"   ✅ Pipeline détectée: azure-pipelines.yml");
            }
            
            if (pipelines.Count == 0)
            {
                Console.WriteLine($"   ⚠️ Aucune pipeline CI détectée dans {projectPath}");
            }
            
            return pipelines;
        }

        /// <summary>
        /// Supprime un dossier et tout son contenu de manière sécurisée.
        /// </summary>
        private void TryDeleteFolder(string path)
        {
            try
            {
                Directory.Delete(path, true);
                Console.WriteLine($"Dossier supprimé : {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Impossible de supprimer {path} : {ex.Message}");
            }
        }
    }
}
