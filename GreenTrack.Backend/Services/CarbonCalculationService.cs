using System;
using System.Diagnostics;
using GreenTrack.Telemetry;
// X-Ray disabled to avoid AWS charges
// using Amazon.XRay.Recorder.Core;

namespace GreenTrack.Backend.Services
{

    /// <summary>
    /// Service for calculating carbon emissions from compute resources.
    /// Based on research from:
    /// - Cloud Carbon Footprint methodology
    /// - Green Software Foundation standards
    /// - Teads Engineering carbon model
    /// </summary>
    public class CarbonCalculationService
    {

        // Power consumption constants (Watts)
        private const double CPU_TDP_WATTS = 180.0;           // Typical server CPU TDP (e.g., Intel Xeon)
        private const double CPU_MIN_WATTS = 10.0;            // Idle CPU power draw
        private const double MEMORY_POWER_PER_GB = 0.375;     // DDR4 power consumption per GB
        private const double DISK_IDLE_WATTS = 0.5;           // SSD idle power
        private const double DISK_ACTIVE_WATTS = 2.0;         // SSD active power
        private const double NETWORK_WATTS_PER_GBPS = 0.06;   // Network interface power
        
        // Infrastructure overhead
        private const double PUE = 1.58;                      // Power Usage Effectiveness (global average)
        private const double PUE_CLOUD = 1.2;                 // Cloud providers (AWS/Azure/GCP average)
        
        // Carbon intensity (kg CO2e per kWh)
        // Source: https://app.electricitymaps.com/
        private const double CARBON_INTENSITY_GLOBAL = 0.475;  // Global average
        private const double CARBON_INTENSITY_EU = 0.276;      // European Union average
        private const double CARBON_INTENSITY_US = 0.417;      // United States average
        private const double CARBON_INTENSITY_RENEWABLE = 0.05; // Renewable energy (solar/wind)
        
        // Embodied carbon (manufacturing emissions)
        private const double EMBODIED_CARBON_SERVER_KG = 1000.0;  // kg CO2e per server
        private const double SERVER_LIFESPAN_HOURS = 35040.0;     // 4 years in hours
        
        /// <summary>
        /// Calculate carbon emissions using a comprehensive model.
        /// </summary>
        /// <param name="cpuCores">Number of CPU cores used (0-N)</param>
        /// <param name="memoryBytes">Memory used in bytes</param>
        /// <param name="durationMinutes">Execution duration in minutes</param>
        /// <param name="region">Geographic region for carbon intensity</param>
        /// <param name="includeEmbodied">Include embodied carbon from hardware manufacturing</param>
        /// <returns>Carbon emissions in kg CO2e</returns>
        public double CalculateCarbonEmissions(
            double cpuCores,
            double memoryBytes,
            double durationMinutes,
            string region = "global",
            bool includeEmbodied = true)
        {
            // X-Ray disabled to avoid AWS charges
            // AWSXRayRecorder.Instance.BeginSubsegment("carbone.calculate.subsegment");
            try
            {
    
                using var activity = Tracing.ActivitySource.StartActivity("carbon.calculate");  //the name of the span is carbon.calculate

                double durationHours = durationMinutes / 60.0;
                
                // 1. CPU Power Consumption
                // Uses linear interpolation between min and max power based on utilization
                double cpuUtilization = Math.Min(cpuCores, 1.0); // Normalize to 0-1 per core
                double cpuPowerPerCore = CPU_MIN_WATTS + (cpuUtilization * (CPU_TDP_WATTS - CPU_MIN_WATTS));
                double totalCpuWatts = cpuPowerPerCore * Math.Max(cpuCores, 1.0);
                
                // 2. Memory Power Consumption
                double memoryGB = memoryBytes / (1024.0 * 1024.0 * 1024.0);
                double memoryWatts = memoryGB * MEMORY_POWER_PER_GB;
                
                // 3. Storage Power (estimated based on typical I/O patterns)
                // Assume 20% active time for CI/CD workloads
                double storageWatts = (DISK_ACTIVE_WATTS * 0.2) + (DISK_IDLE_WATTS * 0.8);
                
                // 4. Network Power (minimal for most CI/CD)
                double networkWatts = NETWORK_WATTS_PER_GBPS * 0.1; // Assume 100 Mbps average
                
                // 5. Total Power Consumption
                double totalWatts = totalCpuWatts + memoryWatts + storageWatts + networkWatts;
                
                // 6. Apply PUE (datacenter efficiency)
                double pue = region.ToLower() == "cloud" ? PUE_CLOUD : PUE;
                double totalWattsWithPUE = totalWatts * pue;
                
                // 7. Energy Consumption
                double energyKwh = (totalWattsWithPUE * durationHours) / 1000.0;
                
                // 8. Carbon Intensity (location-based)
                double carbonIntensity = GetCarbonIntensity(region);
                
                // 9. Operational Carbon
                double operationalCarbon = energyKwh * carbonIntensity;
                
                // 10. Embodied Carbon (amortized over server lifespan)
                double embodiedCarbon = 0;
                if (includeEmbodied)
                {
                    double embodiedCarbonPerHour = EMBODIED_CARBON_SERVER_KG / SERVER_LIFESPAN_HOURS;
                    embodiedCarbon = embodiedCarbonPerHour * durationHours;
                }
                
                // 11. Total Carbon Footprint
                double totalCarbon = operationalCarbon + embodiedCarbon;
                
                activity?.SetTag("carbon.kg", totalCarbon);

                // X-Ray disabled to avoid AWS charges
                // AWSXRayRecorder.Instance.AddAnnotation("totalCarbon", totalCarbon);
                return totalCarbon;

            }
            catch(Exception ex)
            {
                // AWSXRayRecorder.Instance.AddException(ex);
                throw;
            }

            finally
            {
                // AWSXRayRecorder.Instance.EndSubsegment();
            }
        
        }
        
        /// <summary>
        /// Get carbon intensity based on region.
        /// </summary>
        private double GetCarbonIntensity(string region)
        {
            return region.ToLower() switch
            {
                "eu" or "europe" => CARBON_INTENSITY_EU,
                "us" or "usa" or "united states" => CARBON_INTENSITY_US,
                "renewable" or "green" => CARBON_INTENSITY_RENEWABLE,
                "cloud" => CARBON_INTENSITY_US, // Most cloud regions
                _ => CARBON_INTENSITY_GLOBAL
            };
        }
        
        /// <summary>
        /// Calculate carbon with detailed breakdown for reporting.
        /// </summary>
        public CarbonBreakdown CalculateWithBreakdown(
            double cpuCores,
            double memoryBytes,
            double durationMinutes,
            string region = "global")
        {
            double durationHours = durationMinutes / 60.0;
            
            // CPU
            double cpuUtilization = Math.Min(cpuCores, 1.0);
            double cpuPowerPerCore = CPU_MIN_WATTS + (cpuUtilization * (CPU_TDP_WATTS - CPU_MIN_WATTS));
            double totalCpuWatts = cpuPowerPerCore * Math.Max(cpuCores, 1.0);
            
            // Memory
            double memoryGB = memoryBytes / (1024.0 * 1024.0 * 1024.0);
            double memoryWatts = memoryGB * MEMORY_POWER_PER_GB;
            
            // Storage
            double storageWatts = (DISK_ACTIVE_WATTS * 0.2) + (DISK_IDLE_WATTS * 0.8);
            
            // Network
            double networkWatts = NETWORK_WATTS_PER_GBPS * 0.1;
            
            // Total
            double totalWatts = totalCpuWatts + memoryWatts + storageWatts + networkWatts;
            double pue = region.ToLower() == "cloud" ? PUE_CLOUD : PUE;
            double totalWattsWithPUE = totalWatts * pue;
            double energyKwh = (totalWattsWithPUE * durationHours) / 1000.0;
            
            double carbonIntensity = GetCarbonIntensity(region);
            double operationalCarbon = energyKwh * carbonIntensity;
            
            double embodiedCarbonPerHour = EMBODIED_CARBON_SERVER_KG / SERVER_LIFESPAN_HOURS;
            double embodiedCarbon = embodiedCarbonPerHour * durationHours;
            
            return new CarbonBreakdown
            {
                CpuWatts = totalCpuWatts,
                MemoryWatts = memoryWatts,
                StorageWatts = storageWatts,
                NetworkWatts = networkWatts,
                TotalWatts = totalWatts,
                PUE = pue,
                TotalWattsWithPUE = totalWattsWithPUE,
                EnergyKwh = energyKwh,
                CarbonIntensity = carbonIntensity,
                OperationalCarbonKg = operationalCarbon,
                EmbodiedCarbonKg = embodiedCarbon,
                TotalCarbonKg = operationalCarbon + embodiedCarbon,
                Region = region
            };
        }
    }
    
    /// <summary>
    /// Detailed breakdown of carbon calculation components.
    /// </summary>
    public class CarbonBreakdown
    {
        public double CpuWatts { get; set; }
        public double MemoryWatts { get; set; }
        public double StorageWatts { get; set; }
        public double NetworkWatts { get; set; }
        public double TotalWatts { get; set; }
        public double PUE { get; set; }
        public double TotalWattsWithPUE { get; set; }
        public double EnergyKwh { get; set; }
        public double CarbonIntensity { get; set; }
        public double OperationalCarbonKg { get; set; }
        public double EmbodiedCarbonKg { get; set; }
        public double TotalCarbonKg { get; set; }
        public string Region { get; set; } = "global";
        
        public override string ToString()
        {
            return $@"
Carbon Footprint Breakdown:
---------------------------
Power Consumption:
  CPU:     {CpuWatts:F2} W
  Memory:  {MemoryWatts:F2} W
  Storage: {StorageWatts:F2} W
  Network: {NetworkWatts:F2} W
  Total:   {TotalWatts:F2} W
  
Infrastructure:
  PUE:     {PUE:F2}x
  Total:   {TotalWattsWithPUE:F2} W
  
Energy:    {EnergyKwh:F6} kWh

Carbon Emissions:
  Intensity:    {CarbonIntensity:F3} kg CO2e/kWh ({Region})
  Operational:  {OperationalCarbonKg:F6} kg CO2e
  Embodied:     {EmbodiedCarbonKg:F6} kg CO2e
  TOTAL:        {TotalCarbonKg:F6} kg CO2e
";
        }
    }
}
