using Docker.DotNet;
using Docker.DotNet.Models;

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

        // Lister les conteneurs
        public async Task<IList<ContainerListResponse>> ListContainersAsync()
        {
            return await _client.Containers.ListContainersAsync(
                new ContainersListParameters() { All = true }
            );
        }

        // Lancer un conteneur depuis une image
        public async Task<string> RunImageAsync(string image, string? command = null)
        {
            // Télécharge l’image si nécessaire
            await _client.Images.CreateImageAsync(
                new ImagesCreateParameters { FromImage = image, Tag = "latest" },
                null,
                new Progress<JSONMessage>());

            // Crée le conteneur
            var container = await _client.Containers.CreateContainerAsync(new CreateContainerParameters
            {
                Image = image,
                Tty = true,
                Cmd = string.IsNullOrEmpty(command) ? null : command.Split(" ")
            });

            // Démarre le conteneur
            await _client.Containers.StartContainerAsync(container.ID, null);

            return container.ID;
        }

        // Récupérer les logs
        public async Task<string> GetLogsAsync(string containerId)
        {
            using (var stream = await _client.Containers.GetContainerLogsAsync(
                containerId,
                new ContainerLogsParameters
                {
                    ShowStdout = true,
                    ShowStderr = true,
                    Follow = false,
                },
                CancellationToken.None // Remplacement de 'false' par un CancellationToken valide
            ))
            {
                using (var reader = new StreamReader(stream))
                {
                    return await reader.ReadToEndAsync();
                }
            }
        }


    }
}
