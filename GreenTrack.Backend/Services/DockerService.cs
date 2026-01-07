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
            Console.WriteLine($"🔗 Connexion à Docker via : {dockerHost}");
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
                Console.WriteLine("✅ Docker connecté !");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Impossible de se connecter à Docker : {ex.Message}");
            }
        }

        // 🧩 Lecture du fichier .gitlab-ci.yml
        private Dictionary<string, (string Image, List<string> Script)> ParseGitlabCi(string path)
        {
            Console.WriteLine($"🧩 Lecture du fichier YAML : {path}");
            var jobs = new Dictionary<string, (string, List<string>)>();

            try
            {
                using var reader = new StreamReader(path, Encoding.UTF8);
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
                    if (key is "stages" or "image" or "variables") continue;

                    if (entry.Value is YamlMappingNode map && map.Children.ContainsKey("script"))
                    {
                        var image = map.Children.ContainsKey("image")
                            ? map.Children["image"].ToString()
                            : "alpine";

                        var scriptNode = map.Children["script"];
                        var script = scriptNode is YamlSequenceNode seq
                            ? seq.Children.Select(c => c.ToString()).ToList()
                            : new List<string> { scriptNode.ToString() };

                        Console.WriteLine($"✅ Job détecté : {key} → Image={image}, Script=[{string.Join(" && ", script)}]");
                        jobs[key] = (image, script);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur parsing YAML : {ex.Message}");
            }

            Console.WriteLine($"📊 Total jobs détectés : {jobs.Count}");
            return jobs;
        }

        // 🚀 Exécution réelle du pipeline
        public async Task<List<double>> RunRealPipelineAsync(string pipelinePath)
        {
            Console.WriteLine($"\n🚀 DÉBUT EXÉCUTION PIPELINE → {pipelinePath}");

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

            // Combine tous les scripts en une seule commande shell
            string combinedScript = string.Join(" && ", jobs.SelectMany(j => j.Value.Script));
            string image = "gcc:latest"; // 🔧 Forçage image C++

            if (combinedScript.Contains("g++"))
            {
                Console.WriteLine("⚙️ Détection de compilation C++ → Forçage image : gcc:latest");
                image = "gcc:latest";
            }

            Console.WriteLine($"📦 Téléchargement de l’image {image}...");
            await _docker.Images.CreateImageAsync(
                new ImagesCreateParameters { FromImage = image },
                null,
                new Progress<JSONMessage>(m =>
                {
                    if (!string.IsNullOrEmpty(m.Status))
                        Console.WriteLine(m.Status);
                })
            );

            string containerName = $"pipeline_{Path.GetFileName(projectDir)}_{Guid.NewGuid().ToString()[..6]}";
            Console.WriteLine($"📦 Création du conteneur : {containerName}");

            /*var container = await _docker.Containers.CreateContainerAsync(new CreateContainerParameters
            {
                Image = image,
                Name = containerName,
                WorkingDir = "/src",
                Cmd = new[] { "sh", "-c", combinedScript },
                Tty = true
            });
*/
            // Création du conteneur pipeline
            var container = await _docker.Containers.CreateContainerAsync(new CreateContainerParameters
            {
                Image = image,
                Name = containerName,
                WorkingDir = "/src",
                Cmd = new[] { "sh", "-c", combinedScript },
                Tty = true,
                HostConfig = new HostConfig
                {
                    NetworkMode = "greentrack_greentrack-net", // 🔥 le réseau Docker Compose
                    Binds = new[] { $"{projectDir}:/src" }
                }
            });

            // 🔗 Ajout explicite au réseau (sécurité supplémentaire)
            await _docker.Networks.ConnectNetworkAsync("greentrack_greentrack-net", new NetworkConnectParameters
            {
                Container = container.ID
            });

            // 🧱 Création manuelle de l’archive TAR du projet
            string tarPath = Path.Combine(Path.GetTempPath(), $"{containerName}.tar");
            if (File.Exists(tarPath)) File.Delete(tarPath);

            Console.WriteLine($"📦 Création de l’archive TAR pour {projectDir}...");
            var tarProcess = new ProcessStartInfo
            {
                FileName = "tar",
                Arguments = $"-cf \"{tarPath}\" -C \"{projectDir}\" .",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            var process = Process.Start(tarProcess);
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                string error = process.StandardError.ReadToEnd();
                Console.WriteLine($"❌ Erreur création TAR : {error}");
                return new List<double> { 0, 0, 0 };
            }
            Console.WriteLine($"✅ Archive TAR créée : {tarPath}");

            // 🧩 Envoi de l’archive au conteneur
            Console.WriteLine("📤 Copie du projet vers le conteneur...");
            using (var stream = File.OpenRead(tarPath))
            {
                await _docker.Containers.ExtractArchiveToContainerAsync(
                    container.ID,
                    new ContainerPathStatParameters { Path = "/src" },
                    stream
                );
            }
            
            Console.WriteLine($"▶️ Démarrage du conteneur {containerName}...");
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            await _docker.Containers.StartContainerAsync(container.ID, null);
            
            // Collect metrics using Docker inspect after a delay
            double cpu = 0;
            double ram = 0;
            
            // Start monitoring task
            var monitorTask = Task.Run(async () =>
            {
                await Task.Delay(2000); // Wait for container to start working
                try
                {
                    var inspect = await _docker.Containers.InspectContainerAsync(container.ID);
                    if (inspect.State.Running)
                    {
                        // Get stats snapshot
                        var progress = new Progress<ContainerStatsResponse>(stats =>
                        {
                            if (stats.CPUStats?.CPUUsage?.TotalUsage > 0)
                            {
                                var cpuDelta = stats.CPUStats.CPUUsage.TotalUsage - (stats.PreCPUStats?.CPUUsage?.TotalUsage ?? 0);
                                var systemDelta = stats.CPUStats.SystemUsage - (stats.PreCPUStats?.SystemUsage ?? 0);
                                cpu = systemDelta > 0 ? (cpuDelta / (double)systemDelta) * stats.CPUStats.OnlineCPUs : 0;
                                ram = stats.MemoryStats?.Usage ?? 0;
                                Console.WriteLine($"📊 Stats snapshot: CPU={cpu:F2} cores, RAM={ram / 1e6:F2} MB");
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
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Stats collection failed: {ex.Message}");
                }
            });
            
            // Wait for container to finish
            await _docker.Containers.WaitContainerAsync(container.ID);
            stopwatch.Stop();
            double durationMinutes = stopwatch.Elapsed.TotalMinutes;
            
            // Wait for monitoring to complete
            await Task.WhenAny(monitorTask, Task.Delay(1000));
            
            Console.WriteLine($"⏱️ Durée: {durationMinutes:F2} min | CPU: {cpu:F2} cores | RAM: {ram / 1e6:F2} MB");



            // 🧾 Lecture des logs
            Console.WriteLine("📥 Lecture des logs du conteneur...");
            var logs = await _docker.Containers.GetContainerLogsAsync(container.ID, new ContainerLogsParameters
            {
                ShowStdout = true,
                ShowStderr = true,
                Follow = false
            });

            using (var reader = new StreamReader(logs))
            {
                string output = await reader.ReadToEndAsync();
                Console.WriteLine($"📜 [Logs du conteneur] ↓↓↓\n{output}\n📜 [Fin Logs]");
            }

            // Calculate carbon footprint using improved model
            var carbonBreakdown = _carbon.CalculateWithBreakdown(
                cpuCores: cpu,
                memoryBytes: ram,
                durationMinutes: durationMinutes,
                region: "cloud" // Assume cloud environment
            );
            
            Console.WriteLine($"🌍 Carbon Footprint:");
            Console.WriteLine($"   Energy: {carbonBreakdown.EnergyKwh:F6} kWh");
            Console.WriteLine($"   Operational: {carbonBreakdown.OperationalCarbonKg:F6} kg CO2e");
            Console.WriteLine($"   Embodied: {carbonBreakdown.EmbodiedCarbonKg:F6} kg CO2e");
            Console.WriteLine($"   TOTAL: {carbonBreakdown.TotalCarbonKg:F6} kg CO2e");
            Console.WriteLine($"🧱 Conteneur conservé pour inspection : {container.ID}");

            return new List<double> { durationMinutes, cpu, ram };
        }
    }
}
