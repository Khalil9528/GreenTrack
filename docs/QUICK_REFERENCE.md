# GreenTrack Quick Reference Guide

## System Overview

```
User Request → API Controller → Service Layer → Docker/Database → Response
```

## Key Components

### 1. PipelineService
**Purpose:** Orchestrates Git cloning and pipeline execution

**Main Flow:**
1. Clone Git repo
2. Compare with previous version
3. Detect changes
4. Execute pipelines if changed
5. Store results

### 2. DockerService
**Purpose:** Manages Docker containers and collects metrics

**Main Flow:**
1. Parse YAML pipeline
2. Pull Docker image
3. Create container
4. Monitor resources (CPU/RAM)
5. Execute pipeline
6. Calculate carbon

### 3. CarbonCalculationService
**Purpose:** Calculate carbon emissions from resource usage

**Formula:**
```
Total Carbon = Operational Carbon + Embodied Carbon

Operational = Energy (kWh) × Carbon Intensity (kg CO2e/kWh)
Embodied = Manufacturing Emissions / Server Lifespan × Duration
```

## Carbon Calculation Breakdown

### Power Consumption

| Component | Formula | Constants |
|-----------|---------|-----------|
| CPU | `P_min + U × (P_TDP - P_min)` | Min: 10W, TDP: 180W |
| Memory | `(Bytes / 1GB) × 0.375W` | 0.375 W/GB |
| Storage | `2W × 0.2 + 0.5W × 0.8` | Active: 2W, Idle: 0.5W |
| Network | `0.06W × 0.1` | 0.06 W/Gbps |

### Infrastructure Overhead (PUE)
- Cloud: **1.2×**
- Global Average: **1.58×**

### Carbon Intensity (kg CO2e/kWh)
- Global: **0.475**
- EU: **0.276**
- US: **0.417**
- Renewable: **0.05**

## API Quick Reference

### Add Project from Git
```bash
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/user/repo.git"'
```

### Get All Pipelines
```bash
curl http://localhost:5000/api/pipelines | jq .
```

### Get Pipeline History
```bash
curl http://localhost:5000/api/pipelines/{name}/historique | jq .
```

### Get All Projects
```bash
curl http://localhost:5000/api/projects | jq .
```

## Database Schema

```sql
Projects (1) ──< (N) Pipelines

Projects:
  - Id (PK)
  - Name
  - Url
  - CreatedAt

Pipelines:
  - Id (PK)
  - Name
  - RunDate
  - DurationMinutes
  - CpuUsage (Watts)
  - MemoryUsage (Watts)
  - CarbonKg
  - ProjectId (FK)
```

## Example Results Interpretation

```json
{
  "durationMinutes": 0.446,
  "cpuUsage": 128.88,
  "memoryUsage": 0.184,
  "carbonKg": 0.000695
}
```

**Means:**
- **Duration:** 26.7 seconds
- **CPU:** 128.88W (≈0.7 cores at high utilization)
- **Memory:** 0.184W (≈526 MB)
- **Carbon:** 0.695 grams CO2e
  - Operational: 0.483g (from electricity)
  - Embodied: 0.212g (from hardware manufacturing)

## Common Commands

### Start System
```bash
docker-compose up -d
```

### View Logs
```bash
docker-compose logs -f greentrack-api
```

### Restart API
```bash
docker-compose restart greentrack-api
```

### Database Access
```bash
docker-compose exec greentrack-db psql -U postgres -d greentrack
```

### Clean Up Containers
```bash
docker container prune -f
```

## Troubleshooting

### Issue: Docker Connection Failed
**Solution:** Check Docker socket mount
```bash
docker-compose exec greentrack-api ls -la /var/run/docker.sock
```

### Issue: Zero Metrics
**Solution:** Ensure container runs >2 seconds and stats are collected during execution

### Issue: Database Connection
**Solution:** Wait for health check
```bash
docker-compose ps greentrack-db
```

## Performance Tips

1. **Change Detection:** Only runs pipelines when code changes
2. **Async Operations:** Non-blocking I/O throughout
3. **Connection Pooling:** DbContextFactory for thread safety
4. **Resource Limits:** Configure in Docker HostConfig

## Constants Reference

| Constant | Value | Unit |
|----------|-------|------|
| CPU_TDP_WATTS | 180.0 | W |
| CPU_MIN_WATTS | 10.0 | W |
| MEMORY_POWER_PER_GB | 0.375 | W/GB |
| PUE_CLOUD | 1.2 | - |
| CARBON_INTENSITY_US | 0.417 | kg/kWh |
| EMBODIED_CARBON_SERVER | 1000.0 | kg CO2e |
| SERVER_LIFESPAN | 35040.0 | hours |

## File Structure

```
GreenTrack/
├── GreenTrack.Backend/
│   ├── Controllers/
│   │   ├── PipelinesController.cs
│   │   └── ProjectsController.cs
│   ├── Services/
│   │   ├── PipelineService.cs
│   │   ├── DockerService.cs
│   │   ├── CarbonCalculationService.cs
│   │   └── PrometheusService.cs
│   ├── Models/
│   │   ├── Project.cs
│   │   └── Pipeline.cs
│   └── Data/
│       └── GreenTrackContext.cs
├── GreenTrack.Frontend/
├── docker-compose.yml
└── docs/
    ├── GreenTrack_Documentation.tex
    └── QUICK_REFERENCE.md
```

## Key Metrics Explained

### CPU Cores
- **0.0-1.0:** Low utilization (idle/light work)
- **1.0-2.0:** Moderate utilization
- **>2.0:** High utilization (parallel work)

### Power Consumption
- **<50W:** Light workload
- **50-150W:** Typical CI/CD pipeline
- **>150W:** Heavy computation

### Carbon Footprint
- **<0.001 kg:** Quick pipeline (<1 min)
- **0.001-0.01 kg:** Standard pipeline (1-10 min)
- **>0.01 kg:** Long-running pipeline (>10 min)

## Next Steps

1. **View Full Documentation:** Compile `GreenTrack_Documentation.tex`
2. **Explore API:** Try the cURL examples above
3. **Monitor Metrics:** Check Grafana at http://localhost:3000
4. **Optimize Pipelines:** Use carbon data to identify improvements
