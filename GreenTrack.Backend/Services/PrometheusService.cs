using System.Net.Http.Json;
using System.Xml.Linq;

namespace GreenTrack.Backend.Services
{
    public class PrometheusService
    {
        private readonly HttpClient _http;
        private string name;

        public PrometheusService(HttpClient http) => _http = http;

        public async Task<double> QuerySingleValueAsync(string promQl)
        {
            var url = $"http://prometheus:9090/api/v1/query?query={Uri.EscapeDataString(promQl)}";
            var resp = await _http.GetFromJsonAsync<PrometheusResponse>(url);
            if (resp?.data?.result is { Length: > 0 })
            {
                if (resp.data.result[0].value[1] is string s &&
                    double.TryParse(s, System.Globalization.NumberStyles.Float,
                                    System.Globalization.CultureInfo.InvariantCulture, out var v))
                    return v;
            }
            return 0;
        }

        // CPU en nombre de "cœurs utilisés"
        public async Task<double> QueryCpuCoresAsync(string containerName)
        {
            string[] selectors =
            {
                /* $"sum(rate(container_cpu_usage_seconds_total{{name=\"{containerName}\"}}[30s]))",
                 $"sum(rate(container_cpu_usage_seconds_total{{container=\"{containerName}\"}}[30s]))",
                 $"sum(rate(container_cpu_usage_seconds_total{{container_label_com_docker_compose_service=\"{containerName}\"}}[30s]))"*/
                 $"sum(rate(container_cpu_usage_seconds_total{name="greentrack-api"}[30s]))",

            };

            foreach (var q in selectors)
            {
                var v = await QuerySingleValueAsync(q);
                if (v > 0) return v;
            }
            return 20;
        }

        // RAM en octets
        public async Task<double> QueryMemoryBytesAsync(string containerName)
        {
            string[] selectors =
            {
                $"container_memory_usage_bytes{{name=\"{containerName}\"}}",
                $"container_memory_usage_bytes{{container=\"{containerName}\"}}",
                $"container_memory_usage_bytes{{container_label_com_docker_compose_service=\"{containerName}\"}}"
            };

            foreach (var q in selectors)
            {
                var v = await QuerySingleValueAsync(q);
                if (v > 0) return v;
            }
            return 20;
        }
    }

    public class PrometheusResponse { public string status { get; set; } public PrometheusData data { get; set; } }
    public class PrometheusData { public string resultType { get; set; } public PrometheusResult[] result { get; set; } }
    public class PrometheusResult { public Dictionary<string, string> metric { get; set; } public object[] value { get; set; } }
}
