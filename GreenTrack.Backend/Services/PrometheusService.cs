using System.Net.Http.Json;
using System.Text.Json;

namespace GreenTrack.Backend.Services
{
    /// <summary>
    /// Service responsable de la communication avec Prometheus.
    /// Permet d’exécuter des requêtes PromQL et de récupérer des métriques
    /// telles que l’utilisation CPU et mémoire des conteneurs Docker.
    /// </summary>
    public class PrometheusService
    {
        private readonly HttpClient _http;

        /// <summary>
        /// Initialise une nouvelle instance du <see cref="PrometheusService"/>.
        /// </summary>
        /// <param name="http">Instance injectée d’<see cref="HttpClient"/> configurée pour l’accès à Prometheus.</param>
        public PrometheusService(HttpClient http)
        {
            _http = http;
        }

        /// <summary>
        /// Exécute une requête PromQL générique et retourne la moyenne des valeurs numériques obtenues.
        /// </summary>
        /// <param name="promQl">Chaîne PromQL représentant la requête à exécuter sur Prometheus.</param>
        /// <returns>
        /// La valeur moyenne retournée par Prometheus (double),
        /// ou 0 si aucune donnée valide n’a été trouvée ou en cas d’erreur.
        /// </returns>
        /// <remarks>
        /// La méthode interroge l’endpoint <c>/api/v1/query</c> de Prometheus
        /// et tente de parser les résultats JSON pour extraire des valeurs numériques.
        /// </remarks>
        public async Task<double> QuerySingleValueAsync(string promQl)
        {
            try
            {
                var url = $"http://prometheus:9090/api/v1/query?query={Uri.EscapeDataString(promQl)}";
                var resp = await _http.GetFromJsonAsync<PrometheusResponse>(url);

                if (resp?.data?.result != null && resp.data.result.Length > 0)
                {
                    double total = 0;
                    int count = 0;

                    foreach (var r in resp.data.result)
                    {
                        if (r.value.Count >= 2)
                        {
                            string val = r.value[1].ToString();
                            if (double.TryParse(val, System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture, out double v))
                            {
                                total += v;
                                count++;
                            }
                        }
                    }

                    if (count > 0)
                    {
                        var avg = total / count;
                        Console.WriteLine($"✅ Parsed value for {promQl}: {avg}");
                        return avg;
                    }

                    Console.WriteLine($"⚠️ No numeric values found for {promQl}");
                }
                else
                {
                    Console.WriteLine($"⚠️ Empty result for {promQl}");
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Prometheus query failed: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Récupère la consommation CPU d’un conteneur Docker sous forme de nombre de cœurs utilisés.
        /// </summary>
        /// <param name="containerName">Nom du service Docker (label <c>com.docker.compose.service</c>).</param>
        /// <returns>
        /// Nombre moyen de cœurs CPU utilisés par le conteneur pendant les 30 dernières secondes.
        /// Retourne 0 en cas d’erreur ou si aucune donnée n’est disponible.
        /// </returns>
        public async Task<double> QueryCpuCoresAsync(string containerName)
        {
            string promQl =
                $"sum(rate(container_cpu_usage_seconds_total{{container_label_com_docker_compose_service=\"{containerName}\"}}[30s]))";
            var v = await QuerySingleValueAsync(promQl);
            return v;
        }

        /// <summary>
        /// Récupère la quantité de mémoire utilisée par un conteneur Docker en octets.
        /// </summary>
        /// <param name="containerName">Nom du service Docker (label <c>com.docker.compose.service</c>).</param>
        /// <returns>
        /// Taille mémoire moyenne en octets utilisée par le conteneur au moment de la requête.
        /// Retourne 0 en cas d’erreur ou si aucune donnée n’est disponible.
        /// </returns>
        public async Task<double> QueryMemoryBytesAsync(string containerName)
        {
            string promQl =
                $"container_memory_usage_bytes{{container_label_com_docker_compose_service=\"{containerName}\"}}";
            var v = await QuerySingleValueAsync(promQl);
            return v;
        }
    }

    // --------------------------------------------------------------------
    // 🧩 Classes pour la désérialisation de la réponse JSON Prometheus
    // --------------------------------------------------------------------

    /// <summary>
    /// Représente la réponse principale de Prometheus à une requête PromQL.
    /// </summary>
    public class PrometheusResponse
    {
        /// <summary>
        /// Statut global de la réponse ("success" ou "error").
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// Données retournées par Prometheus.
        /// </summary>
        public PrometheusData data { get; set; }
    }

    /// <summary>
    /// Conteneur des résultats Prometheus pour un type de requête donné.
    /// </summary>
    public class PrometheusData
    {
        /// <summary>
        /// Type du résultat ("vector", "matrix", etc.).
        /// </summary>
        public string resultType { get; set; }

        /// <summary>
        /// Tableau des résultats individuels retournés par Prometheus.
        /// </summary>
        public PrometheusResult[] result { get; set; }
    }

    /// <summary>
    /// Représente un résultat unique (métrique) retourné par Prometheus.
    /// </summary>
    public class PrometheusResult
    {
        /// <summary>
        /// Dictionnaire contenant les labels associés à la métrique (par ex. container_name, instance...).
        /// </summary>
        public Dictionary<string, string> metric { get; set; }

        /// <summary>
        /// Liste des valeurs correspondant au timestamp et à la valeur observée.
        /// </summary>
        /// <remarks>
        /// La première valeur (index 0) est un timestamp, la seconde (index 1) est la valeur numérique ou textuelle.
        /// </remarks>
        public List<JsonElement> value { get; set; }
    }
}
