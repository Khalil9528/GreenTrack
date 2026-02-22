using Docker.DotNet;
using Docker.DotNet.Models;
using System.Diagnostics;
using System.Text;
using YamlDotNet.RepresentationModel;
using System.IO;

namespace GreenTrack.Backend.Services
{
    public class DockerService
    {
        private readonly PrometheusService _prom;
        private readonly DockerClient _docker;
        private readonly CarbonCalculationService _carbon;

        public DockerService(PrometheusService prom)
        {
            _prom = prom;
            _carbon = new CarbonCalculationService();

            Console.WriteLine("🔌 Initialisation du client Docker...");
            var dockerHost = Environment.GetEnvironmentVariable("DOCKER_HOST") ?? "unix:///var/run/docker.sock";
            Console.WriteLine($"Etape 1 :🔗 Connexion à Docker via : {dockerHost}");
            _docker = new DockerClientConfiguration(
                new Uri(dockerHost)
            ).CreateClient();
        }

        public async Task InitializeAsync()
        {
            try
            {
                Console.WriteLine("⏳ Test de la connexion Docker...");
                await _docker.System.PingAsync();
                Console.WriteLine("Etape 2 : ✅ Docker connecté !");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Impossible de se connecter à Docker : {ex.Message}");
            }
        }

        /// <summary>
        /// Détecte l'image Docker à utiliser en fonction du YAML ou du contenu des scripts.
        /// </summary>
        private string DetectImage(Dictionary<string, (string Image, List<string> Script)> jobs, string combinedScript)
        {
            // 1. Check if any job specifies an image (use the first non-alpine one)
            foreach (var job in jobs.Values)
            {
                if (!string.IsNullOrEmpty(job.Image) && job.Image != "alpine")
                {
                    Console.WriteLine($"📦 Image détectée depuis YAML : {job.Image}");
                    return job.Image;
                }
            }

            // 2. Auto-detect based on script content
            string scriptLower = combinedScript.ToLowerInvariant();

            // C/C++
            if (scriptLower.Contains("g++") || scriptLower.Contains("gcc") || scriptLower.Contains("cmake") || scriptLower.Contains("make"))
            {
                Console.WriteLine("⚙️ Détection C/C++ → Image : gcc:latest");
                return "gcc:latest";
            }

            // Python
            if (scriptLower.Contains("python") || scriptLower.Contains("pip ") || scriptLower.Contains("pytest") || scriptLower.Contains("poetry"))
            {
                Console.WriteLine("🐍 Détection Python → Image : python:3.11-slim");
                return "python:3.11-slim";
            }

            // Node.js / JavaScript / TypeScript
            if (scriptLower.Contains("npm ") || scriptLower.Contains("yarn") || scriptLower.Contains("pnpm") || scriptLower.Contains("node "))
            {
                Console.WriteLine("📦 Détection Node.js → Image : node:20-alpine");
                return "node:20-alpine";
            }

            // Java / Maven / Gradle
            if (scriptLower.Contains("mvn ") || scriptLower.Contains("gradle") || scriptLower.Contains("javac"))
            {
                Console.WriteLine("☕ Détection Java → Image : maven:3.9-eclipse-temurin-21");
                return "maven:3.9-eclipse-temurin-21";
            }

            // Go
            if (scriptLower.Contains("go build") || scriptLower.Contains("go test") || scriptLower.Contains("go run"))
            {
                Console.WriteLine("🐹 Détection Go → Image : golang:1.22-alpine");
                return "golang:1.22-alpine";
            }

            // Rust
            if (scriptLower.Contains("cargo") || scriptLower.Contains("rustc"))
            {
                Console.WriteLine("🦀 Détection Rust → Image : rust:latest");
                return "rust:latest";
            }

            // .NET / C#
            if (scriptLower.Contains("dotnet"))
            {
                Console.WriteLine("🔷 Détection .NET → Image : mcr.microsoft.com/dotnet/sdk:8.0");
                return "mcr.microsoft.com/dotnet/sdk:8.0";
            }

            // Ruby
            if (scriptLower.Contains("ruby") || scriptLower.Contains("gem ") || scriptLower.Contains("bundle"))
            {
                Console.WriteLine("💎 Détection Ruby → Image : ruby:3.3-slim");
                return "ruby:3.3-slim";
            }

            // PHP
            if (scriptLower.Contains("php") || scriptLower.Contains("composer"))
            {
                Console.WriteLine("🐘 Détection PHP → Image : php:8.3-cli");
                return "php:8.3-cli";
            }

            // Default: use alpine with common tools
            Console.WriteLine("🔧 Aucun langage détecté → Image par défaut : alpine:latest");
            return "alpine:latest";
        }

        // 🧩 Lecture du fichier .gitlab-ci.yml
        private Dictionary<string, (string Image, List<string> Script)> ParseGitlabCi(string path)
        {
            Console.WriteLine($"🧩 Lecture du fichier YAML : {path}");
            var jobs = new Dictionary<string, (string, List<string>)>();

            // Clés réservées GitLab CI qui ne sont pas des jobs
            var reservedKeys = new HashSet<string> 
            { 
                "stages", "image", "variables", "default", "include", 
                "before_script", "after_script", "cache", "services",
                "workflow", "pages"
            };

            try
            {
                // Lire le fichier et normaliser les fins de ligne (Windows -> Unix)
                var content = File.ReadAllText(path).Replace("\r\n", "\n").Replace("\r", "\n");
                using var reader = new StringReader(content);
                var yaml = new YamlStream();
                yaml.Load(reader);

                if (yaml.Documents.Count == 0)
                {
                    Console.WriteLine("⚠️ Fichier YAML vide !");
                    return jobs;
                }

                var root = (YamlMappingNode)yaml.Documents[0].RootNode;
                Console.WriteLine($"📑 Clés trouvées : {string.Join(", ", root.Children.Keys.Select(k => k.ToString()))}");

                foreach (var entry in root.Children)
                {
                    string key = entry.Key.ToString();
                    
                    // Ignorer les clés réservées et les clés commençant par un point (templates)
                    if (reservedKeys.Contains(key) || key.StartsWith(".")) 
                    {
                        Console.WriteLine($"   ⏭️ Ignoré (réservé/template) : {key}");
                        continue;
                    }

                    if (entry.Value is YamlMappingNode map && map.Children.ContainsKey("script"))
                    {
                        // Vérifier si le job est manuel (when: manual)
                        if (map.Children.ContainsKey("when"))
                        {
                            var whenValue = map.Children["when"].ToString();
                            if (whenValue == "manual")
                            {
                                Console.WriteLine($"   ⏭️ Job ignoré (manuel) : {key}");
                                continue;
                            }
                        }

                        // Vérifier si le job nécessite des services (non supporté)
                        if (map.Children.ContainsKey("services"))
                        {
                            Console.WriteLine($"   ⚠️ Job '{key}' nécessite des services Docker - exécution simplifiée");
                            // On continue quand même mais on avertit
                        }

                        // Vérifier les dépendances (artifacts d'autres jobs)
                        if (map.Children.ContainsKey("dependencies"))
                        {
                            var deps = map.Children["dependencies"];
                            Console.WriteLine($"   ⚠️ Job '{key}' a des dépendances : {deps} - peuvent manquer");
                        }

                        // Récupérer l'image
                        var image = map.Children.ContainsKey("image")
                            ? map.Children["image"].ToString()
                            : "alpine";

                        // Récupérer le script
                        var scriptNode = map.Children["script"];
                        var script = scriptNode is YamlSequenceNode seq
                            ? seq.Children.Select(c => c.ToString()).ToList()
                            : new List<string> { scriptNode.ToString() };

                        // Ajouter before_script si présent dans le job
                        if (map.Children.ContainsKey("before_script"))
                        {
                            var beforeNode = map.Children["before_script"];
                            var beforeScript = beforeNode is YamlSequenceNode beforeSeq
                                ? beforeSeq.Children.Select(c => c.ToString()).ToList()
                                : new List<string> { beforeNode.ToString() };
                            script.InsertRange(0, beforeScript);
                        }

                        Console.WriteLine($"✅ Job détecté : {key}");
                        Console.WriteLine($"   Image: {image}");
                        Console.WriteLine($"   Script: {script.Count} commandes");
                        
                        jobs[key] = (image, script);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur parsing YAML : {ex.Message}");
                Console.WriteLine($"   Stack: {ex.StackTrace}");
            }

            Console.WriteLine($"📊 Total jobs détectés : {jobs.Count}");
            return jobs;
        }

        // 🚀 Exécution réelle du pipeline - utilise le nouveau GitLabCIRunner
        public async Task<List<double>> RunRealPipelineAsync(string pipelinePath)
        {
            Console.WriteLine($"\n🚀 DÉBUT EXÉCUTION PIPELINE → {pipelinePath}");

            if (!File.Exists(pipelinePath))
            {
                Console.WriteLine($"❌ Fichier introuvable : {pipelinePath}");
                return new List<double> { 0, 0, 0 };
            }

            // Utiliser le nouveau GitLabCIRunner qui supporte services, artifacts, stages
            var runner = new GitLabCIRunner();
            return await runner.RunPipelineAsync(pipelinePath);
        }

        // 🚀 Ancienne méthode d'exécution (conservée pour compatibilité)
        public async Task<List<double>> RunRealPipelineAsyncLegacy(string pipelinePath)
        {
            Console.WriteLine($"\n🚀 DÉBUT EXÉCUTION PIPELINE (LEGACY) → {pipelinePath}");

            if (!File.Exists(pipelinePath))
            {
                Console.WriteLine($"❌ Fichier introuvable : {pipelinePath}");
                return new List<double> { 0, 0, 0 };
            }

            string projectDir = Path.GetDirectoryName(pipelinePath)!;
            Console.WriteLine($"📁 Dossier projet détecté : {projectDir}");

            var jobs = ParseGitlabCi(pipelinePath);
            if (jobs.Count == 0)
            {
                Console.WriteLine("⚠️ Aucun job détecté !");
                return new List<double> { 0, 0, 0 };
            }

            // Métriques agrégées
            double totalDurationMinutes = 0;
            double maxCpu = 0;
            double maxRam = 0;
            var pipelineStopwatch = Stopwatch.StartNew();

            // Exécuter chaque job séparément
            foreach (var (jobName, (jobImage, jobScript)) in jobs)
            {
                Console.WriteLine($"\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine($"▶️ JOB: {jobName}");
                Console.WriteLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

                // Déterminer l'image pour ce job
                string image = !string.IsNullOrEmpty(jobImage) && jobImage != "alpine"
                    ? jobImage
                    : DetectImage(
                        new Dictionary<string, (string, List<string>)> { { jobName, (jobImage, jobScript) } },
                        string.Join(" ", jobScript)
                    );

                Console.WriteLine($"   📦 Image: {image}");
                Console.WriteLine($"   📜 Script: {string.Join(" && ", jobScript)}");

                // Télécharger l'image
                try
                {
                    await _docker.Images.CreateImageAsync(
                        new ImagesCreateParameters { FromImage = image },
                        null,
                        new Progress<JSONMessage>(m =>
                        {
                            if (!string.IsNullOrEmpty(m.Status) && (m.Status.Contains("Pull") || m.Status.Contains("Download")))
                                Console.WriteLine($"      {m.Status}");
                        })
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ Erreur pull image: {ex.Message}");
                    continue;
                }

                // Construire le script du job
                string jobScriptCombined = string.Join(" && ", jobScript);
                string containerName = $"job_{jobName.Replace("-", "_")}_{Guid.NewGuid().ToString()[..6]}";

                try
                {
                    // Déterminer le chemin de montage correct pour Docker-in-Docker
                    var projectName = Path.GetFileName(projectDir);
                    string bindMount;
                    string workDir = "/src";
                    string networkMode = "bridge"; // Default network
                    
                    // Vérifier si on tourne dans Docker (présence de /.dockerenv)
                    if (File.Exists("/.dockerenv"))
                    {
                        // On est dans Docker (greentrack-api container)
                        // Le volume est nommé avec le préfixe du projet Docker Compose
                        // Le préfixe est le nom du dossier en minuscules
                        string volumeName = "greentrack_greentrack-projects";
                        bindMount = $"{volumeName}:/projects";
                        workDir = $"/projects/{projectName}";
                        networkMode = "greentrack_greentrack-net";
                        
                        Console.WriteLine($"   📁 Mode Docker-in-Docker:");
                        Console.WriteLine($"      Volume: {volumeName}");
                        Console.WriteLine($"      WorkDir: {workDir}");
                        Console.WriteLine($"      Network: {networkMode}");
                        
                        // Vérifier que les fichiers existent dans le volume
                        var testPath = Path.Combine("/app/ClonedProjects", projectName);
                        if (Directory.Exists(testPath))
                        {
                            Console.WriteLine($"   ✅ Dossier projet trouvé: {testPath}");
                            var files = Directory.GetFiles(testPath);
                            Console.WriteLine($"   📄 Fichiers ({files.Length}): {string.Join(", ", files.Select(Path.GetFileName).Take(5))}");
                        }
                        else
                        {
                            Console.WriteLine($"   ⚠️ Dossier projet NON trouvé: {testPath}");
                        }
                    }
                    else
                    {
                        // On est en local, utiliser le chemin direct
                        bindMount = $"{projectDir}:/src";
                        Console.WriteLine($"   📁 Mode local: bind={bindMount}");
                    }
                    
                    // Créer le conteneur
                    var container = await _docker.Containers.CreateContainerAsync(new CreateContainerParameters
                    {
                        Image = image,
                        Name = containerName,
                        WorkingDir = workDir,
                        Cmd = new[] { "sh", "-c", jobScriptCombined },
                        Tty = true,
                        HostConfig = new HostConfig
                        {
                            NetworkMode = networkMode,
                            Binds = new[] { bindMount }
                        }
                    });

                    Console.WriteLine($"   🐳 Conteneur créé: {containerName}");

                    // Démarrer et mesurer
                    var jobStopwatch = Stopwatch.StartNew();
                    await _docker.Containers.StartContainerAsync(container.ID, null);

                    string containerId = container.ID ;
                    
                    // Collecter les métriques pendant l'exécution
                    double jobCpu = 0;
                    double jobRam = 0;

                    var monitorTask = Task.Run(async () =>
                    {
                        await Task.Delay(1500);
                        try
                        {
                            var inspect = await _docker.Containers.InspectContainerAsync(container.ID);
                            if (inspect.State.Running)
                            {
                                var progress = new Progress<ContainerStatsResponse>(stats =>
                                {
                                    if (stats.CPUStats?.CPUUsage?.TotalUsage > 0)
                                    {
                                        var cpuDelta = stats.CPUStats.CPUUsage.TotalUsage - (stats.PreCPUStats?.CPUUsage?.TotalUsage ?? 0);
                                        var systemDelta = stats.CPUStats.SystemUsage - (stats.PreCPUStats?.SystemUsage ?? 0);
                                        jobCpu = systemDelta > 0 ? (cpuDelta / (double)systemDelta) * stats.CPUStats.OnlineCPUs : 0;
                                        jobRam = stats.MemoryStats?.Usage ?? 0;
                                    }
                                });

                                await _docker.Containers.GetContainerStatsAsync(
                                    container.ID,
                                    new ContainerStatsParameters { Stream = false },
                                    progress,
                                    CancellationToken.None
                                );
                            }
                        }
                        catch { }
                    });

                    // Attendre la fin du job
                    var waitResponse = await _docker.Containers.WaitContainerAsync(container.ID);
                    jobStopwatch.Stop();
                    await Task.WhenAny(monitorTask, Task.Delay(500));

                    double jobDuration = jobStopwatch.Elapsed.TotalMinutes;
                    totalDurationMinutes += jobDuration;
                    maxCpu = Math.Max(maxCpu, jobCpu);
                    maxRam = Math.Max(maxRam, jobRam);

                    // Afficher le résultat du job
                    string status = waitResponse.StatusCode == 0 ? "✅ SUCCESS" : $"❌ FAILED (exit {waitResponse.StatusCode})";
                    Console.WriteLine($"   {status} | Durée: {jobDuration:F2} min | CPU: {jobCpu:F2} cores | RAM: {jobRam / 1e6:F2} MB");

                    // Lire les logs si échec
                    if (waitResponse.StatusCode != 0)
                    {
                        try
                        {
                            var logs = await _docker.Containers.GetContainerLogsAsync(container.ID, new ContainerLogsParameters
                            {
                                ShowStdout = true,
                                ShowStderr = true,
                                Tail = "20"
                            });
                            using var logReader = new StreamReader(logs);
                            string logOutput = await logReader.ReadToEndAsync();
                            Console.WriteLine($"   📜 Dernières lignes:\n{logOutput}");
                        }
                        catch { }
                    }

                    // Nettoyer le conteneur
                    await _docker.Containers.RemoveContainerAsync(container.ID, new ContainerRemoveParameters { Force = true });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ Erreur job {jobName}: {ex.Message}");
                }
            }

            pipelineStopwatch.Stop();
            Console.WriteLine($"\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"📊 RÉSUMÉ PIPELINE");
            Console.WriteLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"   Jobs exécutés: {jobs.Count}");
            Console.WriteLine($"   Durée totale: {totalDurationMinutes:F2} min");
            Console.WriteLine($"   CPU max: {maxCpu:F2} cores");
            Console.WriteLine($"   RAM max: {maxRam / 1e6:F2} MB");

            // Calcul carbone
            var carbonBreakdown = _carbon.CalculateWithBreakdown(
                cpuCores: maxCpu,
                memoryBytes: maxRam,
                durationMinutes: totalDurationMinutes,
                region: "cloud"
            );

            Console.WriteLine($"\n🌍 Carbon Footprint:");
            Console.WriteLine($"   Energy: {carbonBreakdown.EnergyKwh:F6} kWh");
            Console.WriteLine($"   Operational: {carbonBreakdown.OperationalCarbonKg:F6} kg CO2e");
            Console.WriteLine($"   Embodied: {carbonBreakdown.EmbodiedCarbonKg:F6} kg CO2e");
            Console.WriteLine($"   TOTAL: {carbonBreakdown.TotalCarbonKg:F6} kg CO2e");

            return new List<double> { totalDurationMinutes, maxCpu, maxRam };
        }
    }
}
