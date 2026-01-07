# GreenTrack Architecture Documentation

## System Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                         User / External System                       │
└────────────────────────────┬────────────────────────────────────────┘
                             │ HTTP/REST
                             │
┌────────────────────────────▼────────────────────────────────────────┐
│                      Frontend (Blazor)                               │
│  - User Interface                                                    │
│  - Data Visualization                                                │
│  - Dashboard                                                         │
└────────────────────────────┬────────────────────────────────────────┘
                             │ HTTP/REST API
                             │
┌────────────────────────────▼────────────────────────────────────────┐
│                    API Layer (ASP.NET Core)                          │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  Controllers                                                  │   │
│  │  - ProjectsController: Manage projects                       │   │
│  │  - PipelinesController: Execute and query pipelines          │   │
│  │  - MetricsController: Retrieve metrics                       │   │
│  └──────────────────────────────────────────────────────────────┘   │
└────────────────────────────┬────────────────────────────────────────┘
                             │
┌────────────────────────────▼────────────────────────────────────────┐
│                      Service Layer                                   │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  PipelineService                                             │   │
│  │  - Clone Git repositories                                    │   │
│  │  - Detect changes                                            │   │
│  │  - Orchestrate pipeline execution                            │   │
│  └──────────────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  DockerService                                               │   │
│  │  - Parse YAML pipelines                                      │   │
│  │  - Manage Docker containers                                  │   │
│  │  - Collect resource metrics                                  │   │
│  └──────────────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  CarbonCalculationService                                    │   │
│  │  - Calculate power consumption                               │   │
│  │  - Compute carbon emissions                                  │   │
│  │  - Generate detailed breakdowns                              │   │
│  └──────────────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  PrometheusService                                           │   │
│  │  - Query Prometheus metrics                                  │   │
│  │  - Aggregate monitoring data                                 │   │
│  └──────────────────────────────────────────────────────────────┘   │
└────────────────┬───────────────────────────┬────────────────────────┘
                 │                           │
                 │                           │
    ┌────────────▼──────────┐   ┌───────────▼──────────────┐
    │  Data Access Layer    │   │   External Services      │
    │  (Entity Framework)   │   │                          │
    │  - GreenTrackContext  │   │  - Docker Engine         │
    │  - Migrations         │   │  - Git Repositories      │
    │  - Models             │   │  - Prometheus            │
    └────────────┬──────────┘   └──────────────────────────┘
                 │
    ┌────────────▼──────────┐
    │  PostgreSQL Database  │
    │  - Projects           │
    │  - Pipelines          │
    └───────────────────────┘
```

## Data Flow: Pipeline Execution

```
1. User Request
   │
   ├─> POST /api/pipelines/add-from-git
   │   Body: "https://gitlab.com/user/repo.git"
   │
2. PipelinesController
   │
   ├─> Validates request
   ├─> Calls PipelineService.AddProjectFromGitAsync()
   │
3. PipelineService
   │
   ├─> Clone repository to /app/ClonedProjects/
   │   │
   │   ├─> First time: Clone and execute
   │   └─> Subsequent: Compare with previous version
   │       │
   │       ├─> Changes detected: Execute pipeline
   │       └─> No changes: Skip execution
   │
4. DockerService.RunRealPipelineAsync()
   │
   ├─> Parse .gitlab-ci.yml
   │   └─> Extract jobs, images, scripts
   │
   ├─> Pull Docker image (e.g., gcc:latest)
   │
   ├─> Create container
   │   ├─> Mount project files
   │   ├─> Configure network
   │   └─> Set working directory
   │
   ├─> Start container
   │
   ├─> Monitor resources (parallel)
   │   ├─> Collect CPU stats
   │   ├─> Collect Memory stats
   │   └─> Track duration
   │
   ├─> Wait for completion
   │
   └─> Return metrics [duration, cpu, ram]
   │
5. CarbonCalculationService
   │
   ├─> Calculate power consumption
   │   ├─> CPU: P_min + U × (P_TDP - P_min)
   │   ├─> Memory: (Bytes / 1GB) × 0.375W
   │   ├─> Storage: 2W × 0.2 + 0.5W × 0.8
   │   └─> Network: 0.06W × 0.1
   │
   ├─> Apply PUE (1.2× for cloud)
   │
   ├─> Calculate energy (kWh)
   │
   ├─> Calculate operational carbon
   │   └─> Energy × Carbon Intensity
   │
   ├─> Calculate embodied carbon
   │   └─> Manufacturing / Lifespan × Duration
   │
   └─> Return total carbon footprint
   │
6. Database Storage
   │
   ├─> Create Project record (if new)
   │
   └─> Create Pipeline record
       ├─> Name
       ├─> RunDate
       ├─> DurationMinutes
       ├─> CpuUsage (Watts)
       ├─> MemoryUsage (Watts)
       ├─> CarbonKg
       └─> ProjectId (FK)
   │
7. Response
   │
   └─> 200 OK: "Projet et pipelines analysés et stockés avec succès !"
```

## Component Interactions

### PipelineService ↔ DockerService

```
PipelineService                    DockerService
      │                                  │
      ├─> ExecutePipelinesAsync()        │
      │                                  │
      │   ┌──────────────────────────────▼────────┐
      │   │ InitializeAsync()                     │
      │   │ - Test Docker connection              │
      │   └──────────────────────────────┬────────┘
      │                                  │
      │   ┌──────────────────────────────▼────────┐
      │   │ RunRealPipelineAsync(yamlPath)        │
      │   │ - Parse YAML                          │
      │   │ - Pull image                          │
      │   │ - Create container                    │
      │   │ - Monitor resources                   │
      │   │ - Execute pipeline                    │
      │   └──────────────────────────────┬────────┘
      │                                  │
      ◄───────── [duration, cpu, ram] ───┘
      │
      ├─> CarbonCalculationService
      │
      └─> Save to Database
```

### DockerService ↔ Docker Engine

```
DockerService                      Docker Engine
      │                                  │
      ├─> Images.CreateImageAsync()      │
      │   (Pull gcc:latest)               │
      │                                  │
      ├─> Containers.CreateContainerAsync()
      │   - Image: gcc:latest            │
      │   - WorkingDir: /src              │
      │   - Cmd: ["sh", "-c", "..."]     │
      │   - Binds: ["/project:/src"]     │
      │                                  │
      ├─> Containers.StartContainerAsync()
      │                                  │
      ├─> Containers.GetContainerStatsAsync()
      │   (Collect CPU/Memory)           │
      │                                  │
      ◄───────── Stats Stream ────────────┤
      │   - CPUStats                     │
      │   - MemoryStats                  │
      │                                  │
      ├─> Containers.WaitContainerAsync()
      │   (Wait for completion)          │
      │                                  │
      └─> Containers.GetContainerLogsAsync()
          (Retrieve output)              │
```

## Database Schema Details

```sql
┌─────────────────────────────────┐
│          Projects               │
├─────────────────────────────────┤
│ Id            SERIAL PRIMARY KEY│
│ Name          TEXT NOT NULL     │
│ Url           TEXT NOT NULL     │
│ CreatedAt     TIMESTAMPTZ       │
└────────────┬────────────────────┘
             │ 1
             │
             │ N
┌────────────▼────────────────────┐
│         Pipelines               │
├─────────────────────────────────┤
│ Id               SERIAL PK      │
│ Name             TEXT           │
│ RunDate          TIMESTAMPTZ    │
│ DurationMinutes  FLOAT8         │
│ CpuUsage         FLOAT8 (Watts) │
│ MemoryUsage      FLOAT8 (Watts) │
│ CarbonKg         FLOAT8         │
│ ProjectId        INT FK         │
└─────────────────────────────────┘

Indexes:
  - IX_Pipelines_ProjectId

Constraints:
  - FK_Pipelines_Projects_ProjectId
    ON DELETE CASCADE
```

## Service Dependencies

```
┌─────────────────────────────────────────┐
│         PipelineService                 │
│  Dependencies:                          │
│  - IDbContextFactory<GreenTrackContext> │
│  - PrometheusService                    │
│  - DockerService (created internally)   │
│  - CarbonCalculationService             │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│          DockerService                  │
│  Dependencies:                          │
│  - PrometheusService                    │
│  - CarbonCalculationService             │
│  - DockerClient (Docker.DotNet)         │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│     CarbonCalculationService            │
│  Dependencies: None (pure calculation)  │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│       PrometheusService                 │
│  Dependencies:                          │
│  - HttpClient (injected)                │
└─────────────────────────────────────────┘
```

## Configuration Flow

```
1. Startup (Program.cs)
   │
   ├─> Configure Services
   │   ├─> AddDbContextFactory<GreenTrackContext>
   │   │   └─> Connection: PostgreSQL
   │   │
   │   ├─> AddHttpClient<PrometheusService>
   │   │   └─> BaseAddress: http://prometheus:9090
   │   │
   │   └─> AddControllers()
   │
   ├─> Configure Middleware
   │   ├─> UseRouting()
   │   ├─> UseAuthorization()
   │   └─> MapControllers()
   │
   └─> Run Migrations
       └─> context.Database.Migrate()
```

## Docker Compose Network

```
┌─────────────────────────────────────────────────────────┐
│              greentrack-net (bridge)                    │
│                                                         │
│  ┌──────────────────┐  ┌──────────────────┐            │
│  │  greentrack-api  │  │ greentrack-db    │            │
│  │  Port: 5000      │  │ Port: 5432       │            │
│  │  Volumes:        │  │ Health Check:    │            │
│  │  - docker.sock   │  │ pg_isready       │            │
│  └──────────────────┘  └──────────────────┘            │
│                                                         │
│  ┌──────────────────┐  ┌──────────────────┐            │
│  │  prometheus      │  │  grafana         │            │
│  │  Port: 9090      │  │  Port: 3000      │            │
│  └──────────────────┘  └──────────────────┘            │
│                                                         │
│  ┌──────────────────┐  ┌──────────────────┐            │
│  │  cadvisor        │  │  dynamodb-local  │            │
│  │  Port: 8080      │  │  Port: 8000      │            │
│  └──────────────────┘  └──────────────────┘            │
└─────────────────────────────────────────────────────────┘
```

## Monitoring Stack

```
┌─────────────────────────────────────────────────────────┐
│                    Monitoring Flow                      │
│                                                         │
│  Docker Containers                                      │
│       │                                                 │
│       ├─> cAdvisor (collects container metrics)        │
│       │       │                                         │
│       │       └─> Exposes /metrics endpoint            │
│       │                                                 │
│       └─> Prometheus (scrapes metrics)                 │
│               │                                         │
│               ├─> Stores time-series data              │
│               │                                         │
│               └─> Provides PromQL API                  │
│                       │                                 │
│                       ├─> PrometheusService queries    │
│                       │                                 │
│                       └─> Grafana visualizes           │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

## Security Considerations

### Docker Socket Access
```
greentrack-api container has access to Docker socket:
  - Volume: /var/run/docker.sock:/var/run/docker.sock
  - Risk: Container can control host Docker
  - Mitigation: Run in isolated environment
```

### Database Credentials
```
Stored in docker-compose.yml:
  - POSTGRES_USER: postgres
  - POSTGRES_PASSWORD: postgres
  
Production: Use secrets management
  - Docker secrets
  - Environment variables from secure vault
```

### Git Repository Access
```
Public repositories: No authentication needed
Private repositories: Requires:
  - SSH keys
  - Personal access tokens
  - Deploy keys
```

## Performance Characteristics

### Pipeline Execution Time
```
Typical breakdown:
  - Git clone: 1-5 seconds
  - Image pull (first time): 10-60 seconds
  - Image pull (cached): <1 second
  - Container creation: <1 second
  - Pipeline execution: Variable (seconds to hours)
  - Metrics collection: 2-5 seconds
  - Database write: <100ms
```

### Resource Usage
```
GreenTrack API:
  - Memory: ~200-300 MB
  - CPU: <5% idle, 10-20% during execution
  
Pipeline Containers:
  - Memory: Depends on workload (100MB - 2GB typical)
  - CPU: Depends on workload (0.1 - 4 cores typical)
```

## Scalability Considerations

### Horizontal Scaling
```
Can scale:
  - Multiple API instances (stateless)
  - Database read replicas
  - Separate Prometheus instances

Cannot easily scale:
  - Docker socket access (single host)
  - Git repository cloning (file system)
```

### Vertical Scaling
```
Increase resources for:
  - More concurrent pipeline executions
  - Larger repositories
  - More complex pipelines
```

## Extension Points

### Adding New Pipeline Types
```
1. Update DockerService.ParseGitlabCi()
2. Add parser for new YAML format
3. Map to common job structure
```

### Adding New Metrics
```
1. Extend Pipeline model
2. Update CarbonCalculationService
3. Add database migration
4. Update API responses
```

### Adding New Carbon Models
```
1. Create new calculation service
2. Implement ICalculationService interface
3. Inject via dependency injection
4. Configure in appsettings.json
```
