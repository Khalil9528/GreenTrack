using System.Diagnostics;
using LibGit2Sharp;
using GreenTrack.Backend.Data;
using GreenTrack.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Docker.DotNet.Models;

namespace GreenTrack.Backend.Services
{
    public class PipelineService
    {
        private readonly IDbContextFactory<GreenTrackContext> _contextFactory;
        private readonly PrometheusService _prom;

        public PipelineService(IDbContextFactory<GreenTrackContext> contextFactory, PrometheusService prom)
        {
            _contextFactory = contextFactory;
            _prom = prom;
        }



        public async Task AddProjectFromGitAsync(string gitUrl)
        {

            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "ClonedProjects");
            Directory.CreateDirectory(basePath);

            string repoName = Path.GetFileNameWithoutExtension(gitUrl.TrimEnd('/'));
            string oldRepoPath = Path.Combine(basePath, repoName);
            string newRepoPath = Path.Combine(basePath, repoName + "_new");

            // 🧹 Supprime l'ancien "new" s’il reste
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

                    // 🔧 Libérer les verrous Git avant suppression
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    // 🔁 Tentative de suppression robuste
                    TryDeleteFolder(oldRepoPath);

                    // ⚙️ Si le dossier existe encore, on renomme l'ancien avant de déplacer le nouveau
                    if (Directory.Exists(oldRepoPath))
                    {
                        string backupPath = oldRepoPath + "_old_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        Directory.Move(oldRepoPath, backupPath);
                        Console.WriteLine($"Ancienne version renommée en {backupPath}");
                    }

                    // ✅ Maintenant on peut déplacer la nouvelle version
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

            // ⚙️ Si changement → exécution réelle
            if (mustRunPipeline)
                await ExecutePipelinesAsync(gitUrl, repoName, oldRepoPath);
        }



        private bool CompareRepositories(string repoPath1, string repoPath2)
        {
            Console.WriteLine("📊 Analyse des différences entre les deux dossiers...");

            // 1️⃣ Énumérer tous les fichiers en ignorant les dossiers .git
            var files1 = EnumerateFilesSkippingGit(repoPath1).ToList();
            var files2 = EnumerateFilesSkippingGit(repoPath2).ToList();

            // 2️⃣ Chemins relatifs normalisés (robuste Windows/Linux)
            var rel1 = files1.Select(f => Path.GetRelativePath(repoPath1, f)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var rel2 = files2.Select(f => Path.GetRelativePath(repoPath2, f)).ToHashSet(StringComparer.OrdinalIgnoreCase);

            bool hasChanges = false;

            // 🔴 Fichiers supprimés
            foreach (var r in rel1.Except(rel2, StringComparer.OrdinalIgnoreCase))
            {
                Console.WriteLine($"🟥 Fichier supprimé : {r}");
                hasChanges = true;
            }

            // 🟢 Fichiers ajoutés
            foreach (var r in rel2.Except(rel1, StringComparer.OrdinalIgnoreCase))
            {
                Console.WriteLine($"🟩 Fichier ajouté : {r}");
                hasChanges = true;
            }

            // 🟡 Fichiers modifiés
            foreach (var r in rel1.Intersect(rel2, StringComparer.OrdinalIgnoreCase))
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

            // ✅ Si aucune différence détectée → ouvrir Meld pour vérification visuelle
            if (!hasChanges)
            {
                Console.WriteLine("✅ Aucun changement significatif détecté.");
                Console.WriteLine("🔍 Ouverture de Meld pour vérification manuelle...");

                /*try
                {
                    var process = new ProcessStartInfo
                    {
                        FileName = @"C:\Program Files (x86)\Meld\Meld",
                        Arguments = $"\"{repoPath1}\" \"{repoPath2}\"",
                        UseShellExecute = true
                    };
                    Process.Start(process);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Impossible d’ouvrir Meld automatiquement : {ex.Message}");
                    Console.WriteLine("💡 Vérifie que Meld est bien installé et ajouté à ton PATH système.");
                }*/
            }

            return hasChanges;
        }



        // Énumère les fichiers en sautant tout dossier nommé ".git"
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
                    if (string.Equals(name, ".git", StringComparison.OrdinalIgnoreCase)) continue; // ⬅️ on ignore SEULEMENT le dossier .git
                    stack.Push(sd);
                }

                IEnumerable<string> files;
                try { files = Directory.EnumerateFiles(dir); }
                catch { continue; }

                foreach (var f in files)
                    yield return f;
            }
        }



        // Comparaison binaire performante (stream, blocs)
        private static bool FilesEqual(string path1, string path2)
        {
            var fi1 = new FileInfo(path1);
            var fi2 = new FileInfo(path2);
            if (!fi1.Exists || !fi2.Exists) return false;
            if (fi1.Length != fi2.Length) return false;

            const int BUFSZ = 81920; // ~80KB
            var buf1 = new byte[BUFSZ];
            var buf2 = new byte[BUFSZ];

            using var s1 = new FileStream(path1, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var s2 = new FileStream(path2, FileMode.Open, FileAccess.Read, FileShare.Read);

            while (true)
            {
                int n1 = s1.Read(buf1, 0, BUFSZ);
                int n2 = s2.Read(buf2, 0, BUFSZ);
                if (n1 != n2) return false;
                if (n1 == 0) break; // EOF
                for (int i = 0; i < n1; i++)
                    if (buf1[i] != buf2[i]) return false;
            }
            return true;
        }



        // ⚙️ Lancer réellement les pipelines dans Docker
        private async Task ExecutePipelinesAsync(string gitUrl, string repoName, string repoPath)
        {
            // Créer d’abord le projet dans un contexte court
            int projectId;
            await using (var context = await _contextFactory.CreateDbContextAsync())
            {
                var project = new Project
                {
                    Name = repoName,
                    Url = gitUrl,
                    CreatedAt = DateTime.UtcNow
                };

                context.Projects.Add(project);
                await context.SaveChangesAsync();
                projectId = project.Id;
            }

            // Ensuite exécuter les pipelines — pas besoin du contexte ici
            var pipelines = DetectPipelines(repoPath);
            if (pipelines.Count == 0)
            {
                Console.WriteLine("⚠️ Aucune pipeline YAML trouvée, rien à exécuter.");
                return;
            }

            var pipelineResults = new List<Pipeline>();

            foreach (var pipelinePath in pipelines)
            {
                var stopwatch = new Stopwatch();
                stopwatch.Start();

                string output = RunPipelineDocker(pipelinePath);

                stopwatch.Stop();

                double durationMinutes = stopwatch.Elapsed.TotalMinutes;
        
                string containerName = "greentrack-api";
                double cpuCores = await _prom.QueryCpuCoresAsync(containerName);
                double memBytes = await _prom.QueryMemoryBytesAsync(containerName);

                double cpuWatts = cpuCores * 65.0; // 65W/core (approx)
                double memWatts = (memBytes / (1024.0 * 1024.0 * 1024.0)) * 3.0; // 3W/Go
                double totalWatts = cpuWatts + memWatts;

                double durationHours = durationMinutes / 60.0;
                double energyKwh = (totalWatts * durationHours) / 1000.0;
                double carbonKg = energyKwh * 0.233;


                pipelineResults.Add(new Pipeline
                {
                    Name = Path.GetFileNameWithoutExtension(pipelinePath),
                    DurationMinutes = durationMinutes,
                    CarbonKg = carbonKg,
                    ProjectId = projectId,
                    RunDate = DateTime.UtcNow
                });
            }

            // Nouveau contexte juste pour écrire en base
            await using (var context = await _contextFactory.CreateDbContextAsync())
            {
                context.Pipelines.AddRange(pipelineResults);
                await context.SaveChangesAsync();
            }

            Console.WriteLine($"✅ {pipelineResults.Count} pipelines enregistrées en base !");
        }



        // 🐳 Construction + exécution Docker réelles
        private string RunPipelineDocker(string pipelinePath)
        {
            string projectDir = Path.GetDirectoryName(pipelinePath);

            // Exécuter docker compose sur le pipeline YAML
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



        // ✅ Détection uniquement des pipelines YAML (ex: .gitlab-ci.yml)
        private List<string> DetectPipelines(string projectPath)
        {
            var yamlFiles = new List<string>();

            // Cherche tous les fichiers YAML dans le projet
            yamlFiles.AddRange(Directory.GetFiles(projectPath, "*.yml", SearchOption.AllDirectories));
            yamlFiles.AddRange(Directory.GetFiles(projectPath, "*.yaml", SearchOption.AllDirectories));

            return yamlFiles;
        }



        // 🗑️ Suppression propre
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
