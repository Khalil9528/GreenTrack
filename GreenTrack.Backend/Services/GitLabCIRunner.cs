using Docker.DotNet;
using Docker.DotNet.Models;
using System.Diagnostics;
using System.Text;
using YamlDotNet.RepresentationModel;

namespace GreenTrack.Backend.Services
{
    /// <summary>
    /// Modèle représentant un job GitLab CI complet
    /// </summary>
    public class GitLabJob
    {
        public string Name { get; set; } = "";
        public string Stage { get; set; } = "test";
        public string Image { get; set; } = "alpine:latest";
        public List<string> Services { get; set; } = new();
        public List<string> BeforeScript { get; set; } = new();
        public List<string> Script { get; set; } = new();
        public List<string> AfterScript { get; set; } = new();
        public Dictionary<string, string> Variables { get; set; } = new();
        public List<string> Dependencies { get; set; } = new();
        public List<string> ArtifactPaths { get; set; } = new();
        public bool IsManual { get; set; } = false;
        public bool AllowFailure { get; set; } = false;
    }

    /// <summary>
    /// Modèle représentant un pipeline GitLab CI complet
    /// </summary>
    public class GitLabPipeline
    {
        public List<string> Stages { get; set; } = new() { "build", "test", "deploy" };
        public string DefaultImage { get; set; } = "alpine:latest";
        public Dictionary<string, string> GlobalVariables { get; set; } = new();
        public List<string> GlobalBeforeScript { get; set; } = new();
        public List<string> GlobalAfterScript { get; set; } = new();
        public Dictionary<string, GitLabJob> Jobs { get; set; } = new();
    }

    /// <summary>
    /// Résultat d'exécution d'un job
    /// </summary>
    public class JobResult
    {
        public string JobName { get; set; } = "";
        public bool Success { get; set; }
        public double DurationMinutes { get; set; }
        public double CpuCores { get; set; }
        public double MemoryBytes { get; set; }
        public string Logs { get; set; } = "";
        public string ArtifactsPath { get; set; } = "";
    }

    /// <summary>
    /// Runner GitLab CI complet supportant services, artifacts, stages, variables
    /// </summary>
    public class GitLabCIRunner
    {
        private readonly DockerClient _docker;
        private readonly CarbonCalculationService _carbon;
        private readonly string _volumeName;
        private readonly bool _isInDocker;

        public GitLabCIRunner()
        {
            _carbon = new CarbonCalculationService();
            
            var dockerHost = Environment.GetEnvironmentVariable("DOCKER_HOST") ?? "unix:///var/run/docker.sock";
            _docker = new DockerClientConfiguration(new Uri(dockerHost)).CreateClient();
            
            _isInDocker = File.Exists("/.dockerenv");
            _volumeName = "greentrack_greentrack-projects";
            
            Console.WriteLine($"🔌 GitLabCIRunner initialisé (Docker-in-Docker: {_isInDocker})");
        }
        
        /// <summary>
        /// Crée un réseau temporaire pour un job avec ses services
        /// </summary>
        private async Task<string> CreateJobNetworkAsync(string jobName)
        {
            var networkName = $"job_net_{jobName}_{Guid.NewGuid().ToString()[..6]}";
            try
            {
                await _docker.Networks.CreateNetworkAsync(new NetworksCreateParameters
                {
                    Name = networkName,
                    Driver = "bridge",
                    IPAM = new IPAM
                    {
                        Driver = "default"
                    }
                });
                Console.WriteLine($"   🌐 Réseau créé: {networkName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ⚠️ Erreur création réseau: {ex.Message}");
                return "bridge"; // Fallback
            }
            return networkName;
        }
        
        /// <summary>
        /// Supprime un réseau temporaire
        /// </summary>
        private async Task DeleteJobNetworkAsync(string networkName)
        {
            if (networkName == "bridge") return;
            try
            {
                await _docker.Networks.DeleteNetworkAsync(networkName);
            }
            catch { }
        }

        /// <summary>
        /// Parse un fichier .gitlab-ci.yml complet
        /// </summary>
        public GitLabPipeline ParsePipeline(string yamlPath)
        {
            Console.WriteLine($"\n📄 Parsing pipeline: {yamlPath}");
            var pipeline = new GitLabPipeline();

            try
            {
                var content = File.ReadAllText(yamlPath).Replace("\r\n", "\n").Replace("\r", "\n");
                using var reader = new StringReader(content);
                var yaml = new YamlStream();
                yaml.Load(reader);

                if (yaml.Documents.Count == 0) return pipeline;

                var root = (YamlMappingNode)yaml.Documents[0].RootNode;

                // Parse stages
                if (root.Children.ContainsKey("stages"))
                {
                    var stagesNode = root.Children["stages"] as YamlSequenceNode;
                    if (stagesNode != null)
                    {
                        pipeline.Stages = stagesNode.Children.Select(s => s.ToString()).ToList();
                    }
                }
                Console.WriteLine($"   Stages: {string.Join(" → ", pipeline.Stages)}");

                // Parse default image
                if (root.Children.ContainsKey("image"))
                {
                    pipeline.DefaultImage = root.Children["image"].ToString();
                }

                // Parse global variables
                if (root.Children.ContainsKey("variables"))
                {
                    pipeline.GlobalVariables = ParseVariables(root.Children["variables"]);
                }

                // Parse global before_script
                if (root.Children.ContainsKey("before_script"))
                {
                    pipeline.GlobalBeforeScript = ParseScriptList(root.Children["before_script"]);
                }

                // Parse jobs
                var reservedKeys = new HashSet<string> 
                { 
                    "stages", "image", "variables", "default", "include", 
                    "before_script", "after_script", "cache", "services", "workflow"
                };

                foreach (var entry in root.Children)
                {
                    string key = entry.Key.ToString();
                    if (reservedKeys.Contains(key) || key.StartsWith(".")) continue;

                    if (entry.Value is YamlMappingNode jobNode && jobNode.Children.ContainsKey("script"))
                    {
                        var job = ParseJob(key, jobNode, pipeline);
                        if (!job.IsManual)
                        {
                            pipeline.Jobs[key] = job;
                            Console.WriteLine($"   ✅ Job: {key} (stage: {job.Stage}, image: {job.Image})");
                        }
                        else
                        {
                            Console.WriteLine($"   ⏭️ Job ignoré (manuel): {key}");
                        }
                    }
                }

                Console.WriteLine($"   📊 Total: {pipeline.Jobs.Count} jobs");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Erreur parsing: {ex.Message}");
            }

            return pipeline;
        }

        private GitLabJob ParseJob(string name, YamlMappingNode node, GitLabPipeline pipeline)
        {
            var job = new GitLabJob { Name = name };

            // Stage
            job.Stage = node.Children.ContainsKey("stage") 
                ? node.Children["stage"].ToString() 
                : "test";

            // Image
            job.Image = node.Children.ContainsKey("image")
                ? node.Children["image"].ToString()
                : pipeline.DefaultImage;

            // Services
            if (node.Children.ContainsKey("services"))
            {
                job.Services = ParseServicesList(node.Children["services"]);
            }

            // Variables (merge with global)
            job.Variables = new Dictionary<string, string>(pipeline.GlobalVariables);
            if (node.Children.ContainsKey("variables"))
            {
                foreach (var v in ParseVariables(node.Children["variables"]))
                {
                    job.Variables[v.Key] = v.Value;
                }
            }

            // Scripts
            job.BeforeScript = node.Children.ContainsKey("before_script")
                ? ParseScriptList(node.Children["before_script"])
                : new List<string>(pipeline.GlobalBeforeScript);

            job.Script = ParseScriptList(node.Children["script"]);

            if (node.Children.ContainsKey("after_script"))
            {
                job.AfterScript = ParseScriptList(node.Children["after_script"]);
            }

            // Dependencies
            if (node.Children.ContainsKey("dependencies"))
            {
                job.Dependencies = ParseScriptList(node.Children["dependencies"]);
            }

            // Artifacts
            if (node.Children.ContainsKey("artifacts") && node.Children["artifacts"] is YamlMappingNode artifacts)
            {
                if (artifacts.Children.ContainsKey("paths"))
                {
                    job.ArtifactPaths = ParseScriptList(artifacts.Children["paths"]);
                }
            }

            // Manual
            if (node.Children.ContainsKey("when"))
            {
                job.IsManual = node.Children["when"].ToString() == "manual";
            }

            // Allow failure
            if (node.Children.ContainsKey("allow_failure"))
            {
                job.AllowFailure = node.Children["allow_failure"].ToString().ToLower() == "true";
            }

            return job;
        }

        private List<string> ParseScriptList(YamlNode node)
        {
            if (node is YamlSequenceNode seq)
                return seq.Children.Select(c => c.ToString()).ToList();
            return new List<string> { node.ToString() };
        }

        private List<string> ParseServicesList(YamlNode node)
        {
            var services = new List<string>();
            if (node is YamlSequenceNode seq)
            {
                foreach (var item in seq.Children)
                {
                    if (item is YamlScalarNode scalar)
                        services.Add(scalar.ToString());
                    else if (item is YamlMappingNode map && map.Children.ContainsKey("name"))
                        services.Add(map.Children["name"].ToString());
                }
            }
            return services;
        }

        private Dictionary<string, string> ParseVariables(YamlNode node)
        {
            var vars = new Dictionary<string, string>();
            if (node is YamlMappingNode map)
            {
                foreach (var kv in map.Children)
                {
                    vars[kv.Key.ToString()] = kv.Value.ToString();
                }
            }
            return vars;
        }

        /// <summary>
        /// Exécute un pipeline complet
        /// </summary>
        public async Task<List<double>> RunPipelineAsync(string yamlPath)
        {
            var pipeline = ParsePipeline(yamlPath);
            var projectDir = Path.GetDirectoryName(yamlPath)!;
            var projectName = Path.GetFileName(projectDir);
            var artifactsDir = Path.Combine(projectDir, ".artifacts");
            
            Directory.CreateDirectory(artifactsDir);

            var results = new List<JobResult>();
            double totalDuration = 0, maxCpu = 0, maxRam = 0;

            // Exécuter les jobs par stage
            foreach (var stage in pipeline.Stages)
            {
                var stageJobs = pipeline.Jobs.Values.Where(j => j.Stage == stage).ToList();
                if (stageJobs.Count == 0) continue;

                Console.WriteLine($"\n{'=',-50}");
                Console.WriteLine($"📦 STAGE: {stage.ToUpper()}");
                Console.WriteLine($"{'=',-50}");

                foreach (var job in stageJobs)
                {
                    var result = await RunJobAsync(job, projectDir, projectName, artifactsDir, results);
                    results.Add(result);

                    totalDuration += result.DurationMinutes;
                    maxCpu = Math.Max(maxCpu, result.CpuCores);
                    maxRam = Math.Max(maxRam, result.MemoryBytes);

                    if (!result.Success && !job.AllowFailure)
                    {
                        Console.WriteLine($"❌ Pipeline échoué au job: {job.Name}");
                        break;
                    }
                }
            }

            // Cleanup
            try { Directory.Delete(artifactsDir, true); } catch { }

            return new List<double> { totalDuration, maxCpu, maxRam };
        }

        /// <summary>
        /// Exécute un job avec ses services
        /// </summary>
        private async Task<JobResult> RunJobAsync(GitLabJob job, string projectDir, string projectName, string artifactsDir, List<JobResult> previousResults)
        {
            Console.WriteLine($"\n▶️ JOB: {job.Name}");
            
            var result = new JobResult { JobName = job.Name };
            var serviceContainers = new List<string>();
            var stopwatch = Stopwatch.StartNew();
            string jobNetwork = "bridge";

            try
            {
                // 1. Créer un réseau dédié si le job a des services
                if (job.Services.Count > 0)
                {
                    jobNetwork = await CreateJobNetworkAsync(job.Name);
                    Console.WriteLine($"   🔧 Démarrage des services: {string.Join(", ", job.Services)}");
                    serviceContainers = await StartServicesAsync(job, jobNetwork);
                    
                    // Attendre que les services soient prêts
                    Console.WriteLine($"   ⏳ Attente démarrage services (5s)...");
                    await Task.Delay(5000);
                }

                // 2. Copier les artifacts des dépendances
                foreach (var dep in job.Dependencies)
                {
                    var depResult = previousResults.FirstOrDefault(r => r.JobName == dep);
                    if (depResult != null && !string.IsNullOrEmpty(depResult.ArtifactsPath))
                    {
                        Console.WriteLine($"   📦 Copie artifacts de: {dep}");
                        CopyArtifacts(depResult.ArtifactsPath, projectDir);
                    }
                }

                // 3. Préparer le script complet
                var fullScript = new List<string>();
                fullScript.AddRange(job.BeforeScript);
                fullScript.AddRange(job.Script);
                fullScript.AddRange(job.AfterScript);

                var scriptCombined = string.Join(" && ", fullScript);
                Console.WriteLine($"   📜 Script: {fullScript.Count} commandes");

                // 4. Pull l'image
                await PullImageAsync(job.Image);

                // 5. Créer et exécuter le conteneur
                var (success, logs, cpu, ram) = await RunContainerAsync(job, projectDir, projectName, scriptCombined, jobNetwork);

                result.Success = success;
                result.Logs = logs;
                result.CpuCores = cpu;
                result.MemoryBytes = ram;

                // 6. Récupérer les artifacts
                if (success && job.ArtifactPaths.Count > 0)
                {
                    result.ArtifactsPath = Path.Combine(artifactsDir, job.Name);
                    Directory.CreateDirectory(result.ArtifactsPath);
                    foreach (var artifactPath in job.ArtifactPaths)
                    {
                        var src = Path.Combine(projectDir, artifactPath);
                        if (Directory.Exists(src) || File.Exists(src))
                        {
                            CopyArtifacts(src, result.ArtifactsPath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Erreur: {ex.Message}");
                result.Success = false;
                result.Logs = ex.Message;
            }
            finally
            {
                // Arrêter les services
                foreach (var containerId in serviceContainers)
                {
                    try
                    {
                        await _docker.Containers.StopContainerAsync(containerId, new ContainerStopParameters());
                        await _docker.Containers.RemoveContainerAsync(containerId, new ContainerRemoveParameters());
                    }
                    catch { }
                }
                
                // Supprimer le réseau du job
                await DeleteJobNetworkAsync(jobNetwork);

                stopwatch.Stop();
                result.DurationMinutes = stopwatch.Elapsed.TotalMinutes;
            }

            var status = result.Success ? "✅ SUCCESS" : "❌ FAILED";
            Console.WriteLine($"   {status} | Durée: {result.DurationMinutes:F2} min | CPU: {result.CpuCores:F2} cores | RAM: {result.MemoryBytes / 1024 / 1024:F2} MB");

            return result;
        }

        private async Task<List<string>> StartServicesAsync(GitLabJob job, string networkName)
        {
            var containerIds = new List<string>();

            foreach (var service in job.Services)
            {
                var serviceName = service.Split(':')[0].Replace("/", "-").Split('-').Last();
                var containerName = $"svc_{job.Name}_{serviceName}_{Guid.NewGuid().ToString()[..6]}";

                Console.WriteLine($"      🚀 Service: {service} (alias: {serviceName})");

                try
                {
                    await PullImageAsync(service);

                    // Variables d'environnement pour les services courants
                    var envVars = new List<string>();
                    if (service.Contains("postgres"))
                    {
                        envVars.Add($"POSTGRES_DB={job.Variables.GetValueOrDefault("POSTGRES_DB", "test")}");
                        envVars.Add($"POSTGRES_USER={job.Variables.GetValueOrDefault("POSTGRES_USER", "postgres")}");
                        envVars.Add($"POSTGRES_PASSWORD={job.Variables.GetValueOrDefault("POSTGRES_PASSWORD", "postgres")}");
                        envVars.Add("POSTGRES_HOST_AUTH_METHOD=trust");
                    }
                    else if (service.Contains("redis"))
                    {
                        // Redis n'a pas besoin de config spéciale
                    }
                    else if (service.Contains("mysql") || service.Contains("mariadb"))
                    {
                        envVars.Add($"MYSQL_DATABASE={job.Variables.GetValueOrDefault("MYSQL_DATABASE", "test")}");
                        envVars.Add($"MYSQL_ROOT_PASSWORD={job.Variables.GetValueOrDefault("MYSQL_ROOT_PASSWORD", "root")}");
                        envVars.Add("MYSQL_ALLOW_EMPTY_PASSWORD=yes");
                    }
                    else if (service.Contains("mongo"))
                    {
                        envVars.Add($"MONGO_INITDB_DATABASE={job.Variables.GetValueOrDefault("MONGO_INITDB_DATABASE", "test")}");
                    }

                    var container = await _docker.Containers.CreateContainerAsync(new CreateContainerParameters
                    {
                        Image = service,
                        Name = containerName,
                        Env = envVars,
                        HostConfig = new HostConfig
                        {
                            NetworkMode = networkName
                        },
                        // Alias réseau pour que le job puisse accéder au service par son nom
                        NetworkingConfig = new NetworkingConfig
                        {
                            EndpointsConfig = new Dictionary<string, EndpointSettings>
                            {
                                [networkName] = new EndpointSettings
                                {
                                    Aliases = new List<string> { serviceName, service.Split(':')[0].Replace("/", "-") }
                                }
                            }
                        }
                    });

                    await _docker.Containers.StartContainerAsync(container.ID, null);
                    containerIds.Add(container.ID);
                    Console.WriteLine($"      ✅ Service démarré: {serviceName} (ID: {container.ID[..12]})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"      ⚠️ Erreur service {service}: {ex.Message}");
                }
            }

            return containerIds;
        }

        private async Task<(bool Success, string Logs, double Cpu, double Ram)> RunContainerAsync(
            GitLabJob job, string projectDir, string projectName, string script, string networkName)
        {
            var containerName = $"job_{job.Name.Replace("-", "_")}_{Guid.NewGuid().ToString()[..6]}";
            string containerId = "";
            double cpu = 0, ram = 0;

            try
            {
                // Préparer les variables d'environnement
                var envVars = job.Variables.Select(kv => $"{kv.Key}={kv.Value}").ToList();
                
                // Ajouter des variables CI standard
                envVars.Add("CI=true");
                envVars.Add("GITLAB_CI=true");
                envVars.Add("DEBIAN_FRONTEND=noninteractive");

                // Variables CI GitLab standard pour compatibilité des scripts
                string ciWorkDir;
                if (_isInDocker)
                    ciWorkDir = $"/projects/{projectName}";
                else
                    ciWorkDir = "/src";

                envVars.Add($"CI_PROJECT_DIR={ciWorkDir}");
                envVars.Add($"CI_PROJECT_NAME={projectName}");
                envVars.Add($"CI_PROJECT_PATH={projectName}");
                envVars.Add("CI_COMMIT_BRANCH=main");
                envVars.Add($"CI_DEFAULT_BRANCH=main");
                envVars.Add("CI_PIPELINE_SOURCE=push");
                envVars.Add($"CI_COMMIT_SHA={Guid.NewGuid():N}");
                
                // Pour les images Node.js, désactiver le prompt interactif de corepack
                if (job.Image.Contains("node"))
                {
                    envVars.Add("COREPACK_ENABLE_DOWNLOAD_PROMPT=0");
                }
                
                // Ajouter les variables de connexion aux services
                foreach (var service in job.Services)
                {
                    var serviceName = service.Split(':')[0].Replace("/", "-");
                    if (service.Contains("postgres"))
                    {
                        envVars.Add($"POSTGRES_HOST={serviceName}");
                        envVars.Add($"DATABASE_URL=postgresql://{job.Variables.GetValueOrDefault("POSTGRES_USER", "postgres")}:{job.Variables.GetValueOrDefault("POSTGRES_PASSWORD", "postgres")}@{serviceName}:5432/{job.Variables.GetValueOrDefault("POSTGRES_DB", "test")}");
                    }
                    else if (service.Contains("redis"))
                    {
                        envVars.Add($"REDIS_HOST={serviceName}");
                        envVars.Add($"REDIS_URL=redis://{serviceName}:6379");
                    }
                    else if (service.Contains("mysql") || service.Contains("mariadb"))
                    {
                        envVars.Add($"MYSQL_HOST={serviceName}");
                    }
                    else if (service.Contains("mongo"))
                    {
                        envVars.Add($"MONGO_HOST={serviceName}");
                        envVars.Add($"MONGODB_URL=mongodb://{serviceName}:27017");
                    }
                }

                // Déterminer le bind mount
                string bindMount;
                string workDir;
                
                if (_isInDocker)
                {
                    bindMount = $"{_volumeName}:/projects";
                    workDir = $"/projects/{projectName}";
                }
                else
                {
                    bindMount = $"{projectDir}:/src";
                    workDir = "/src";
                }

                var container = await _docker.Containers.CreateContainerAsync(new CreateContainerParameters
                {
                    Image = job.Image,
                    Name = containerName,
                    WorkingDir = workDir,
                    Cmd = new[] { "sh", "-c", script },
                    Env = envVars,
                    Tty = true,
                    HostConfig = new HostConfig
                    {
                        NetworkMode = networkName,
                        Binds = new[] { bindMount },
                        // Augmenter les limites de mémoire pour les builds lourds
                        Memory = 4L * 1024 * 1024 * 1024, // 4GB
                        MemorySwap = 8L * 1024 * 1024 * 1024 // 8GB swap
                    },
                    // Configuration DNS via les options réseau
                    NetworkingConfig = networkName != "bridge" ? new NetworkingConfig
                    {
                        EndpointsConfig = new Dictionary<string, EndpointSettings>
                        {
                            [networkName] = new EndpointSettings()
                        }
                    } : null
                });

                containerId = container.ID;
                await _docker.Containers.StartContainerAsync(containerId, null);

                // Collecter les métriques
                var metricsTask = Task.Run(async () =>
                {
                    await Task.Delay(1500);
                    try
                    {
                        var inspect = await _docker.Containers.InspectContainerAsync(containerId);
                        if (inspect.State.Running)
                        {
                            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                            await _docker.Containers.GetContainerStatsAsync(containerId, 
                                new ContainerStatsParameters { Stream = false },
                                new Progress<ContainerStatsResponse>(stats =>
                                {
                                    if (stats.CPUStats?.CPUUsage?.TotalUsage > 0)
                                    {
                                        var cpuDelta = stats.CPUStats.CPUUsage.TotalUsage - (stats.PreCPUStats?.CPUUsage?.TotalUsage ?? 0);
                                        var systemDelta = stats.CPUStats.SystemUsage - (stats.PreCPUStats?.SystemUsage ?? 0);
                                        cpu = systemDelta > 0 ? (cpuDelta / (double)systemDelta) * stats.CPUStats.OnlineCPUs : 0;
                                        ram = stats.MemoryStats?.Usage ?? 0;
                                    }
                                }), cts.Token);
                        }
                    }
                    catch { }
                });

                // Attendre la fin du conteneur
                var waitResponse = await _docker.Containers.WaitContainerAsync(containerId);
                await metricsTask;

                // Récupérer les logs
                string logs = "";
                try
                {
                    var logsStream = await _docker.Containers.GetContainerLogsAsync(containerId,
                        true, // tty
                        new ContainerLogsParameters { ShowStdout = true, ShowStderr = true });
                    var (stdout, stderr) = await logsStream.ReadOutputToEndAsync(default);
                    logs = stdout + stderr;
                }
                catch
                {
                    // Fallback si erreur de lecture des logs
                    logs = "(logs unavailable)";
                }

                // Cleanup
                await _docker.Containers.RemoveContainerAsync(containerId, new ContainerRemoveParameters { Force = true });

                return (waitResponse.StatusCode == 0, logs, cpu, ram);
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(containerId))
                {
                    try { await _docker.Containers.RemoveContainerAsync(containerId, new ContainerRemoveParameters { Force = true }); }
                    catch { }
                }
                return (false, ex.Message, 0, 0);
            }
        }

        private async Task PullImageAsync(string image)
        {
            Console.WriteLine($"   📥 Pull image: {image}");
            try
            {
                await _docker.Images.CreateImageAsync(
                    new ImagesCreateParameters { FromImage = image },
                    null,
                    new Progress<JSONMessage>(m => { })
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ⚠️ Pull warning: {ex.Message}");
            }
        }

        private void CopyArtifacts(string source, string destination)
        {
            if (File.Exists(source))
            {
                File.Copy(source, Path.Combine(destination, Path.GetFileName(source)), true);
            }
            else if (Directory.Exists(source))
            {
                foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
                {
                    var relativePath = Path.GetRelativePath(source, file);
                    var destPath = Path.Combine(destination, relativePath);
                    Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
                    File.Copy(file, destPath, true);
                }
            }
        }
    }
}
