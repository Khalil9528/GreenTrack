# 🌱 GreenTrack – Suivi et analyse carbone des pipelines CI/CD

## 🧩 Présentation

**GreenTrack** est une plateforme open source développée en **.NET 8 / Blazor / Docker** permettant de **suivre, mesurer et analyser la consommation énergétique** des pipelines CI/CD.  
Elle s’appuie sur **Prometheus**, **cAdvisor** et **Grafana** pour collecter les métriques de performance et les transformer en estimations de **consommation énergétique (kWh)** et **empreinte carbone (kgCO₂)**.

🎯 **Objectif :** sensibiliser les développeurs à l’impact environnemental de leurs builds et déploiements.

---

## ⚙️ Architecture du projet

```
GreenTrack/
│
├── GreenTrack.Backend/        # API REST en ASP.NET Core
│   ├── Services/              # PrometheusService, DockerService, PipelineService
│   ├── Controllers/           # Endpoints HTTP
│   ├── prometheus/            # Fichier prometheus.yml
│   └── Dockerfile
│
├── GreenTrack.FrontEnd/       # Interface Blazor Server (Dashboard + graphiques)
│   ├── Pages/
│   └── wwwroot/
│
├── docker-compose.yml         # Orchestration complète de la stack
└── README.md
```

---

## 🧠 Fonctionnalités principales

| Fonction | Description |
|-----------|--------------|
| 🔍 **Suivi des pipelines** | Clonage d’un dépôt Git, détection et exécution automatique des pipelines Docker Compose |
| ⚙️ **Mesure CPU / RAM** | Collecte temps réel via Prometheus et cAdvisor |
| ⚡ **Calcul énergétique** | Conversion CPU/RAM en Watts → kWh → CO₂ |
| 📈 **Tableau de bord Grafana** | Visualisation des consommations et du carbone par projet |
| 🐳 **Exécution Docker contrôlée** | Exécution sécurisée via la librairie [Docker.DotNet](https://github.com/microsoft/Docker.DotNet) |
| 💾 **Persistance PostgreSQL** | Stockage des pipelines, métriques et projets |
| 🌍 **Interface Web Blazor** | Consultation en temps réel et gestion des projets |

---

## 🧰 Stack technique

| Outil | Usage |
|-------|-------|
| **.NET 8 / ASP.NET Core** | API & logique métier |
| **Blazor Server** | Interface utilisateur |
| **PostgreSQL** | Base de données |
| **Entity Framework Core** | ORM |
| **Prometheus** | Collecte des métriques système |
| **cAdvisor** | Surveillance des conteneurs Docker |
| **Grafana** | Visualisation des données |
| **Docker.DotNet** | Gestion des conteneurs Docker depuis le backend |
| **Docker Compose** | Orchestration multi-services |

---

## 🚀 Installation locale

### 1️⃣ Cloner le projet
```bash
git clone https://github.com/Khalil9528/GreenTrack.git
cd GreenTrack
```

### 2️⃣ Lancer la stack Docker complète
```bash
docker compose up --build
```

Les services suivants seront disponibles :
| Service | Port | Description |
|----------|------|-------------|
| Backend API (.NET) | **5000** | API REST principale |
| Frontend Blazor | **7220** | Interface web |
| PostgreSQL | **5432** | Base de données |
| Prometheus | **9090** | Requêtes PromQL |
| Grafana | **3000** | Dashboard |
| cAdvisor | **8080** | Monitoring conteneurs |

---

## ⚙️ Utilisation

1. Accéder au dashboard : [http://localhost:7220](http://localhost:7220)  
2. Ajouter un projet Git à suivre (via URL)
3. L’API :
   - Clone le dépôt dans `ClonedProjects/`
   - Détecte les pipelines Docker Compose
   - Exécute chaque pipeline via **Docker.DotNet**
   - Mesure les ressources CPU/RAM (Prometheus)
   - Calcule l’énergie et le carbone
   - Sauvegarde le tout dans PostgreSQL
4. Visualiser les résultats dans **Grafana** ou l’UI Blazor.

---

## 📊 Exemple de calcul d’empreinte carbone

```csharp
double cpuWatts = cpuCores * 65.0;           // 65W/core
double memWatts = (memBytes / 1e9) * 3.0;    // 3W/Go RAM
double totalWatts = cpuWatts + memWatts;
double durationHours = durationMinutes / 60.0;
double energyKwh = (totalWatts * durationHours) / 1000.0;
double carbonKg = energyKwh * 0.233;         // Facteur CO₂ : 0.233 kg/kWh
```

---

## 📈 Visualisation (Grafana)

Accéder à : [http://localhost:3000](http://localhost:3000)

➡️ Identifiant par défaut :  
```
admin / admin
```

Une fois connecté, importer le dashboard de métriques situé dans :
```
./grafana/provisioning/dashboards/
```

---

## 🧾 Licence

MIT © 2025 – **GreenTrack**  
Ce projet est libre et open source.  
Vous pouvez le modifier, le redistribuer et le réutiliser à condition de conserver la mention d’auteur.

---

## 🧑‍💻 Auteur

**Khalil Benkhali**  
Étudiant ingénieur à [ISIMA Clermont-Ferrand](https://isima.fr)  
👨‍💻 Passionné de DevOps, Cloud & Green IT  
📧 [khalilbk9528@gmail.com](mailto:khalilbk9528@gmail.com)  
🐙 GitHub : [@Khalil9528](https://github.com/Khalil9528)
