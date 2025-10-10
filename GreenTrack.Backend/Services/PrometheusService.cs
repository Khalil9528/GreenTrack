using System.Net.Http.Json;
using System.Text.Json;

namespace GreenTrack.Backend.Services
{
    public class PrometheusService
    {
        private readonly HttpClient _http;

        public PrometheusService(HttpClient http)
        {
            _http = http;
        }

        // --- Méthode générique pour exécuter une requête PromQL ---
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

        // --- CPU en nombre de "cœurs utilisés" ---
        public async Task<double> QueryCpuCoresAsync(string containerName)
        {
            string promQl =
                $"sum(rate(container_cpu_usage_seconds_total{{container_label_com_docker_compose_service=\"{containerName}\"}}[30s]))";
            var v = await QuerySingleValueAsync(promQl);
            return v;
        }

        // --- RAM en octets ---
        public async Task<double> QueryMemoryBytesAsync(string containerName)
        {
            string promQl =
                $"container_memory_usage_bytes{{container_label_com_docker_compose_service=\"{containerName}\"}}";
            var v = await QuerySingleValueAsync(promQl);
            return v;
        }
    }

    // --- Classes pour désérialiser la réponse JSON de Prometheus ---
    public class PrometheusResponse
    {
        public string status { get; set; }
        public PrometheusData data { get; set; }
    }

    public class PrometheusData
    {
        public string resultType { get; set; }
        public PrometheusResult[] result { get; set; }
    }

    public class PrometheusResult
    {
        public Dictionary<string, string> metric { get; set; }

        // Utilise List<JsonElement> pour décoder tout type JSON (string, nombre, etc.)
        public List<JsonElement> value { get; set; }
    }
}
