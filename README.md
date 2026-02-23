# GreenTrack

Plateforme de mesure de l'empreinte carbone des pipelines CI/CD. GreenTrack clone un dépôt Git, détecte et exécute ses pipelines dans des conteneurs Docker isolés, collecte les métriques CPU/RAM en temps réel, et calcule l'empreinte carbone associée selon les méthodologies Cloud Carbon Footprint et Teads Engineering.

Projet de fin d'études réalisé à l'ISIMA (filière F2 — Génie Logiciel et Systèmes Informatiques).

## Table des matières

- [Architecture](#architecture)
- [Stack technique](#stack-technique)
- [Structure du projet](#structure-du-projet)
- [Prérequis](#prérequis)
- [Installation](#installation)
- [Utilisation](#utilisation)
- [Services backend](#services-backend)
- [Modèle de calcul carbone](#modèle-de-calcul-carbone)
- [Pipeline CI/CD](#pipeline-cicd)
- [Monitoring](#monitoring)
- [API REST](#api-rest)
- [Tests](#tests)
- [Auteurs](#auteurs)
- [Licence](#licence)

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Docker Compose (8 services)               │
│                                                              │
│  ┌──────────────┐    ┌──────────────────┐    ┌───────────┐  │
│  │   Frontend    │───▶│   Backend API    │───▶│PostgreSQL │  │
│  │  Next.js 16   │    │  ASP.NET Core 8  │    │    15     │  │
│  │  port 3001    │    │   port 5000      │    │ port 5432 │  │
│  └──────────────┘    └────────┬─────────┘    └───────────┘  │
│                               │                              │
│                    ┌──────────┼──────────┐                   │
│                    ▼          ▼          ▼                    │
│              ┌──────────┐ ┌──────┐ ┌────────┐               │
│              │  Docker   │ │Prom. │ │Grafana │               │
│              │  Socket   │ │ 9090 │ │  3000  │               │
│              └──────────┘ └──┬───┘ └────────┘               │
│                              ▼                               │
│                         ┌─────────┐   ┌──────────┐          │
│                         │cAdvisor │   │ X-Ray    │          │
│                         │  8080   │   │  daemon  │          │
│                         └─────────┘   └──────────┘          │
└─────────────────────────────────────────────────────────────┘
```

Le backend communique directement avec le daemon Docker via le socket Unix pour créer et gérer les conteneurs d'exécution des jobs CI/CD. Les métriques sont collectées via l'API Docker Stats et exposées à Prometheus.

## Stack technique

### Backend

| Technologie | Rôle |
|---|---|
| .NET 8 / ASP.NET Core | API REST et logique métier |
| Entity Framework Core 9 | ORM, migrations PostgreSQL |
| Docker.DotNet | Gestion des conteneurs via le socket Docker |
| LibGit2Sharp | Clonage des dépôts Git |
| YamlDotNet | Parsing des fichiers `.gitlab-ci.yml` |
| OpenTelemetry | Tracing distribué |
| AWS X-Ray | Tracing cloud |
| prometheus-net | Exposition des métriques |

### Frontend

| Technologie | Rôle |
|---|---|
| Next.js 16 | Framework React avec SSR |
| React 19 | UI |
| Tailwind CSS | Styling |
| Radix UI | Composants accessibles |
| Recharts | Graphiques (empreinte carbone) |
| next-themes | Thème sombre/clair |
| Lucide React | Icônes |
| pnpm | Gestionnaire de paquets |

### Infrastructure

| Technologie | Rôle |
|---|---|
| Docker Compose | Orchestration des 8 services |
| PostgreSQL 15 | Stockage des projets, pipelines et métriques |
| Prometheus | Collecte des métriques système |
| Grafana | Dashboards de visualisation |
| cAdvisor | Monitoring des conteneurs Docker |

## Structure du projet

```
GreenTrack/
├── GreenTrack.Backend/           # API REST ASP.NET Core
│   ├── Controllers/
│   │   ├── ProjectsController.cs     # CRUD projets + déclenchement analyse
│   │   ├── PipelinesController.cs    # Consultation des pipelines
│   │   └── MetricsController.cs      # Métriques Prometheus
│   ├── Services/
│   │   ├── PipelineService.cs        # Orchestration : clone, parse, exécute
│   │   ├── DockerService.cs          # Gestion conteneurs Docker
│   │   ├── GitLabCIRunner.cs         # Exécution des jobs GitLab CI
│   │   ├── CarbonCalculationService.cs # Calcul empreinte carbone
│   │   ├── PrometheusService.cs      # Collecte métriques Prometheus
│   │   ├── ComparaisonService.cs     # Comparaison entre exécutions
│   │   ├── OptimizationService.cs    # Suggestions d'optimisation
│   │   └── MeldService.cs            # Fusion de résultats
│   ├── Models/
│   │   ├── Project.cs                # Entité projet
│   │   └── Pipeline.cs              # Entité pipeline (métriques)
│   ├── Data/
│   │   └── GreenTrackContext.cs      # DbContext EF Core
│   ├── Migrations/                   # Migrations PostgreSQL
│   ├── Telemetry/                    # Configuration OpenTelemetry / X-Ray
│   ├── prometheus/
│   │   └── prometheus.yml            # Configuration Prometheus
│   ├── Dockerfile
│   └── Program.cs                    # Point d'entrée, DI, middleware
│
├── GreenTrack.Backend.Tests/        # Tests unitaires xUnit
│
├── front/                           # Frontend Next.js
│   ├── app/
│   │   ├── page.tsx                     # Page d'accueil
│   │   ├── calculate/page.tsx           # Soumission d'un dépôt + attente
│   │   ├── pipelines/page.tsx           # Liste des pipelines
│   │   └── project/[encodedUrl]/page.tsx # Résultats d'un projet
│   ├── components/
│   │   ├── navigation.tsx               # Barre de navigation
│   │   ├── green-tips-bubbles.tsx       # 100 conseils Green IT animés
│   │   ├── theme-provider.tsx           # Thème sombre/clair
│   │   └── ui/                          # Composants Radix/shadcn
│   ├── lib/
│   │   └── api.ts                       # Client API backend
│   └── Dockerfile
│
├── grafana/
│   └── provisioning/               # Dashboards et datasources Grafana
│
├── docker-compose.yml               # Orchestration complète (8 services)
├── .gitlab-ci.yml                   # Pipeline CI/CD GitLab
├── .env.example                     # Variables d'environnement (template)
└── docs/
    └── latex/                       # Rapport, slides, diagrammes UML
```

## Prérequis

- **Docker** >= 24.0 et **Docker Compose** >= 2.0
- Le daemon Docker doit être accessible via `/var/run/docker.sock`
- **Git** (pour le clonage des dépôts analysés)

Pour le développement local sans Docker :
- .NET SDK 8.0
- Node.js >= 20 + pnpm
- PostgreSQL 15

## Installation

### Avec Docker Compose (recommandé)

```bash
# Cloner le dépôt
git clone https://gitlab.com/khalil_benkhali/GreenTrack.git
cd GreenTrack

# Configurer les variables d'environnement
cp .env.example .env
# Éditer .env avec vos clés AWS (optionnel, pour X-Ray)

# Lancer la stack complète
docker compose up --build
```

Les services démarrent sur les ports suivants :

| Service | Port | URL |
|---|---|---|
| Frontend Next.js | 3001 | http://localhost:3001 |
| Backend API | 5000 | http://localhost:5000 |
| PostgreSQL | 5432 | — |
| Prometheus | 9090 | http://localhost:9090 |
| Grafana | 3000 | http://localhost:3000 |
| cAdvisor | 8080 | http://localhost:8080 |
| DynamoDB Local | 8000 | — |
| X-Ray Daemon | 2000/udp | — |

### Développement local

```bash
# Backend
cd GreenTrack.Backend
dotnet restore
dotnet run

# Frontend (dans un autre terminal)
cd front
pnpm install
pnpm dev
```

## Utilisation

1. Ouvrir http://localhost:3001
2. Aller sur la page **Calculate**
3. Entrer l'URL d'un dépôt Git contenant un `.gitlab-ci.yml`
   - Exemple : `https://gitlab.com/gitlab-org/project-templates/go-micro.git`
4. GreenTrack va :
   - Cloner le dépôt via LibGit2Sharp
   - Détecter et parser le fichier `.gitlab-ci.yml`
   - Déterminer l'image Docker pour chaque job (spécifiée ou détectée automatiquement)
   - Exécuter chaque job dans un conteneur Docker isolé
   - Collecter les métriques CPU/RAM via l'API Docker Stats
   - Calculer l'empreinte carbone (opérationnelle + embarquée)
   - Sauvegarder les résultats en base PostgreSQL
5. Consulter les résultats sur la page du projet : durée, consommation, empreinte CO2 par job et totale

Pendant le temps d'attente, des bulles flottantes affichent 100 conseils Green IT.

### Langages détectés automatiquement

Si un job ne spécifie pas d'image Docker, GreenTrack détecte le langage à partir des commandes du script :

| Langage | Image Docker | Commandes détectées |
|---|---|---|
| C/C++ | `gcc:latest` | g++, gcc, cmake |
| Python | `python:3.11-slim` | python, pip |
| Node.js | `node:20-alpine` | npm, yarn, pnpm |
| Java | `maven:3.9-eclipse-temurin-21` | mvn, gradle |
| Go | `golang:1.22-alpine` | go build |
| Rust | `rust:latest` | cargo, rustc |
| .NET/C# | `mcr.microsoft.com/dotnet/sdk:8.0` | dotnet |
| Ruby | `ruby:3.3-slim` | ruby, gem |
| PHP | `php:8.3-cli` | php, composer |

## Services backend

### PipelineService

Orchestrateur principal. Gère le flux complet : clonage du dépôt, détection des fichiers de pipeline, parsing YAML, ordonnancement des jobs par stage, et délégation de l'exécution au `GitLabCIRunner`.

### DockerService

Interface avec le daemon Docker via `Docker.DotNet`. Gère le pull des images, la création/démarrage/arrêt des conteneurs, la collecte des métriques via `Docker Stats API`, et le nettoyage des conteneurs après exécution.

### GitLabCIRunner

Exécute un job GitLab CI dans un conteneur Docker. Construit le script shell à partir du `before_script` + `script`, injecte les variables CI standard (`CI_PROJECT_DIR`, `CI_COMMIT_BRANCH`, etc.), monte le code source, et collecte les métriques pendant l'exécution.

### CarbonCalculationService

Calcule l'empreinte carbone à partir des métriques collectées en combinant le carbone opérationnel (consommation électrique) et le carbone embarqué (fabrication du matériel).

## Modèle de calcul carbone

Basé sur les méthodologies [Cloud Carbon Footprint](https://www.cloudcarbonfootprint.org/) (Thoughtworks) et [Teads Engineering](https://engineering.teads.com/).

### Formules

```
P_cpu = P_min + utilisation × (P_max - P_min)
P_total = (P_cpu × n_cores + P_ram + P_autres) × PUE
E_kwh = P_total × durée_heures / 1000
C_opérationnel = E_kwh × I_carbone
C_embarqué = C_fabrication / T_vie × durée_utilisation
C_total = C_opérationnel + C_embarqué
```

### Constantes

| Paramètre | Valeur | Source |
|---|---|---|
| P_min (idle) | 10 W | CCF |
| P_max (TDP) | 180 W | CCF |
| PUE cloud | 1.2 | Moyenne datacenters |
| I_carbone | 0.417 kg CO2e/kWh | US grid average |
| RAM DDR4 | 0.375 W/GB | CCF |
| C_fabrication | 1000 kg CO2e | Teads |
| T_vie serveur | 4 ans | Teads |

### Exemple

Pour un pipeline de 4.40 min avec 145.55 W CPU et 39 MB RAM :
- Énergie : 0.0129 kWh
- Carbone opérationnel : 5.37 g CO2e
- Carbone embarqué : 2.09 g CO2e
- **Total : 7.48 g CO2e**

## Pipeline CI/CD

Le fichier `.gitlab-ci.yml` du projet définit 4 jobs sur 3 stages :

```
build ──▶ test ──▶ docker
  │         │        │
  ├─ build-backend   ├─ test-backend   ├─ docker-build (manuel)
  └─ build-frontend
```

| Job | Stage | Image | Description |
|---|---|---|---|
| `build-backend` | build | `dotnet/sdk:8.0` | Restore + build .NET Release |
| `build-frontend` | build | `node:20-alpine` | pnpm install + next build |
| `test-backend` | test | `dotnet/sdk:8.0` | Tests xUnit + couverture |
| `docker-build` | docker | `docker:24` | Build des images Docker (manuel) |

## Monitoring

### Prometheus (port 9090)

Collecte les métriques exposées par le backend ASP.NET Core via `prometheus-net` et les métriques conteneurs via cAdvisor.

### Grafana (port 3000)

Identifiants par défaut : `admin` / `admin`

Les dashboards provisionnés automatiquement sont dans `grafana/provisioning/`. Ils affichent :
- Consommation CPU/RAM par conteneur
- Durée des pipelines
- Empreinte carbone par projet

### cAdvisor (port 8080)

Monitoring temps réel de tous les conteneurs Docker de la machine.

## API REST

Le backend expose les endpoints suivants sur le port 5000 :

### Projets

| Méthode | Endpoint | Description |
|---|---|---|
| `GET` | `/api/projects` | Liste tous les projets |
| `GET` | `/api/projects/{id}` | Détail d'un projet avec ses pipelines |
| `POST` | `/api/projects/from-git?url={url}` | Ajoute un projet depuis une URL Git, déclenche l'analyse |
| `DELETE` | `/api/projects/{id}` | Supprime un projet |

### Pipelines

| Méthode | Endpoint | Description |
|---|---|---|
| `GET` | `/api/pipelines` | Liste toutes les pipelines |
| `GET` | `/api/pipelines/{id}` | Détail d'une pipeline (métriques, CO2) |

### Métriques

| Méthode | Endpoint | Description |
|---|---|---|
| `GET` | `/metrics` | Métriques Prometheus (format OpenMetrics) |

Documentation Swagger disponible sur http://localhost:5000/swagger.

## Tests

```bash
cd GreenTrack.Backend.Tests
dotnet test --configuration Release --collect:"XPlat Code Coverage"
```

Les tests couvrent les services de calcul carbone, le parsing YAML et la logique d'orchestration.

## Auteurs

| Nom | Rôle |
|---|---|
| **Khalil BENKHALI** | Backend, architecture, DevOps |
| **Taha AIT AHMED OUAAL** | Frontend |

Encadrants : **Loic YON**, **Aurelie AUBERT** — ISIMA, Clermont-Ferrand

## Licence

MIT — 2025
