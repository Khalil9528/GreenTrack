using Docker.DotNet;
using Docker.DotNet.Models;
using System.Text;

namespace GreenTrack.Backend.Services
{
    public class DockerService
    {
        private readonly DockerClient _client;

        public DockerService()
        {
            // ✅ Connexion à Docker Desktop sous Windows via Named Pipe
            _client = new DockerClientConfiguration(
                new Uri("npipe://./pipe/docker_engine")
            ).CreateClient();
        }

        /// <summary>
        /// Liste tous les conteneurs Docker (en cours ou arrêtés)
        /// </summary>
        public async Task<IList<ContainerListResponse>> ListContainersAsync()
        {
            return await _client.Containers.ListContainersAsync(new ContainersListParameters
            {
                All = true
            });
        }

        /// <summary>
        /// Lance un conteneur à partir d’une image donnée (la télécharge si nécessaire)
        /// </summary>
        /// <param name="image">Nom de l'image Docker (ex: "ubuntu", "mcr.microsoft.com/dotnet/sdk:8.0")</param>
        /// <param name="command">Commande optionnelle à exécuter (ex: "dotnet run")</param>
        /// <returns>ID du conteneur créé</returns>
        public async Task<string> RunImageAsync(string image, string? command = null)
        {
            // 🧩 Télécharge l’image si elle n’existe pas localement
            await _client.Images.CreateImageAsync(
                new ImagesCreateParameters { FromImage = image, Tag = "latest" },
                authConfig: null,
                progress: new Progress<JSONMessage>()
            );

            // 🏗️ Crée le conteneur
            var container = await _client.Containers.CreateContainerAsync(new CreateContainerParameters
            {
                Image = image,
                Tty = true,
                Cmd = string.IsNullOrWhiteSpace(command) ? null : command.Split(' ')
            });

            // 🚀 Démarre le conteneur
            bool started = await _client.Containers.StartContainerAsync(container.ID, new ContainerStartParameters());
            if (!started)
                throw new Exception($"Échec du démarrage du conteneur pour l'image '{image}'");

            return container.ID;
        }

        /// <summary>
        /// Récupère les logs d’un conteneur (stdout + stderr)
        /// </summary>
        /// <param name="containerId">ID du conteneur</param>
        /// <returns>Contenu complet des logs</returns>
        public async Task<string> GetLogsAsync(string containerId)
        {
            var logParams = new ContainerLogsParameters
            {
                ShowStdout = true,
                ShowStderr = true,
                Follow = false
            };

            using var stream = await _client.Containers.GetContainerLogsAsync(containerId, logParams, CancellationToken.None);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }

        /// <summary>
        /// Supprime un conteneur existant (optionnel mais recommandé pour nettoyer après exécution)
        /// </summary>
        public async Task RemoveContainerAsync(string containerId, bool force = true)
        {
            await _client.Containers.RemoveContainerAsync(containerId, new ContainerRemoveParameters
            {
                Force = force
            });
        }
    }
}
