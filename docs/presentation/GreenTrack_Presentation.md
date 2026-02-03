---
marp: true
theme: default
paginate: true
backgroundColor: #fff
style: |
  section {
    font-family: 'Segoe UI', Arial, sans-serif;
  }
  h1, h2 {
    color: #2d5a27;
  }
  .columns {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 1rem;
  }
---

<!-- _class: lead -->
<!-- _backgroundColor: #e8f5e9 -->

# 🌱 GreenTrack

## Analyse de l'Empreinte Carbone des Pipelines CI/CD

**Présenté par :** Khalil Benkhali
**Date :** 2026

---

# 📋 Sommaire

1. Contexte et Problématique
2. Objectifs du Projet
3. Architecture Technique
4. Fonctionnement de GreenTrack
5. Calcul de l'Empreinte Carbone
6. Technologies Utilisées
7. Démonstration
8. Résultats et Perspectives

---

# 🌍 Contexte

> **Le numérique représente 4% des émissions mondiales de gaz à effet de serre** — et ce chiffre double tous les 4 ans.

- Les datacenters consomment **1% de l'électricité mondiale**
- Les pipelines CI/CD s'exécutent **des millions de fois par jour**
- Peu d'outils permettent de **mesurer l'impact environnemental** du développement logiciel

---

# ❓ Problématique

<div style="text-align: center; background: #fff3e0; padding: 20px; border-radius: 10px; margin: 20px;">
<em style="font-size: 1.3em;">Comment mesurer et réduire l'empreinte carbone des pipelines CI/CD ?</em>
</div>

### Défis identifiés :
- Absence de visibilité sur la consommation des pipelines
- Difficulté à isoler les ressources consommées par job
- Manque de standards pour le calcul carbone du logiciel

---

# 🎯 Objectifs du Projet

<div class="columns">
<div>

### Objectifs Principaux
- Mesurer la consommation CPU/Mémoire
- Calculer l'empreinte carbone
- Fournir un historique des exécutions
- Permettre la comparaison

</div>
<div>

### Objectifs Secondaires
- Interface de visualisation intuitive
- API RESTful pour l'intégration
- Support multi-projets
- Détection automatique des changements

</div>
</div>

---

# 🏗️ Architecture Générale

```
┌─────────────────────────────────────────────────────────┐
│                    Frontend (Next.js)                    │
└───────────────────────────┬─────────────────────────────┘
                            │ HTTP/REST
┌───────────────────────────▼─────────────────────────────┐
│                  Backend API (ASP.NET Core)              │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────────┐ │
│  │PipelineService│ │DockerService │ │CarbonCalculation │ │
│  └──────────────┘ └──────────────┘ └──────────────────┘ │
└────────┬──────────────────┬─────────────────┬───────────┘
         │                  │                 │
    ┌────▼────┐      ┌──────▼──────┐   ┌──────▼──────┐
    │PostgreSQL│      │   Docker    │   │ Prometheus  │
    └──────────┘      └─────────────┘   └─────────────┘
```

---

# 🐳 Infrastructure Docker

| Service | Rôle | Port |
|---------|------|------|
| greentrack-api | Backend ASP.NET Core | 5000 |
| greentrack-frontend | Interface Next.js | 3001 |
| greentrack-db | Base PostgreSQL | 5432 |
| prometheus | Collecte métriques | 9090 |
| grafana | Visualisation | 3000 |
| xray-daemon | Tracing AWS | 2000 |

---

# ⚙️ Workflow d'Analyse

```
┌──────────┐    ┌───────────┐    ┌───────────┐    ┌─────────┐
│ 1.Clonage│ -> │2.Détection│ -> │3.Exécution│ -> │4.Calcul │
│   Git    │    │ Changements│    │  Docker   │    │ Carbone │
└──────────┘    └───────────┘    └───────────┘    └─────────┘
```

### Étapes détaillées :
1. **Clonage** : Récupération du dépôt Git
2. **Détection** : Comparaison avec la version précédente
3. **Exécution** : Pipeline dans conteneur isolé
4. **Calcul** : Empreinte carbone selon les métriques

---

# 🔒 Exécution Isolée des Pipelines

<div class="columns">
<div>

### Principe
- Chaque job dans un **conteneur dédié**
- Isolation complète du système hôte
- Mesure précise des ressources
- Environnement reproductible

</div>
<div>

### Métriques collectées
- **CPU** : Utilisation en cœurs
- **Mémoire** : Consommation en bytes
- **Durée** : Temps d'exécution
- **Statut** : Succès/Échec

</div>
</div>

> L'API Docker Stats collecte les métriques en temps réel

---

# 🧮 Calcul de l'Empreinte Carbone

### Modèle basé sur Green Software Foundation

**Puissance CPU :**
$$P_{CPU} = P_{min} + U_{CPU} \times (P_{TDP} - P_{min})$$

**Énergie :**
$$E = \frac{P_{total} \times PUE \times t}{1000} \text{ [kWh]}$$

**Carbone :**
$$C_{total} = E \times I_{carbon} + C_{embodied}$$

---

# 📊 Paramètres du Modèle

<div class="columns">
<div>

| Paramètre | Valeur |
|-----------|--------|
| CPU TDP | 180 W |
| CPU Min | 10 W |
| Mémoire | 0.375 W/GB |
| PUE Cloud | 1.2 |

</div>
<div>

| Région | kg CO2e/kWh |
|--------|-------------|
| Mondial | 0.475 |
| Europe | 0.276 |
| USA | 0.417 |
| Renouvelable | 0.05 |

</div>
</div>

**Carbone embarqué :** 1000 kg CO2e / 35040 heures (4 ans)

---

# 🛠️ Technologies Utilisées

<div class="columns">
<div>

### Backend
- **ASP.NET Core 8.0** - API REST
- **Entity Framework Core** - ORM
- **Docker.DotNet** - Gestion conteneurs
- **PostgreSQL** - Base de données

### DevOps
- **Docker Compose** - Orchestration
- **GitLab CI/CD** - Pipeline
- **AWS X-Ray** - Tracing

</div>
<div>

### Frontend
- **Next.js** - Framework React
- **TypeScript** - Typage

### Monitoring
- **Prometheus** - Métriques
- **Grafana** - Dashboards
- **cAdvisor** - Stats conteneurs

</div>
</div>

---

# 🔌 API REST

| Endpoint | Méthode | Description |
|----------|---------|-------------|
| `/api/projects` | GET | Liste des projets |
| `/api/projects` | POST | Créer un projet |
| `/api/pipelines/add-from-git` | POST | Analyser un dépôt Git |
| `/api/pipelines` | GET | Liste des exécutions |
| `/api/pipelines/{name}/historique` | GET | Historique d'un pipeline |

---

# 🔄 Pipeline CI/CD du Projet

```
    ┌─────────┐         ┌─────────┐         ┌─────────┐
    │  BUILD  │   -->   │  TEST   │   -->   │ DOCKER  │
    │ .NET &  │         │ Unitaires│         │ Images  │
    │ Next.js │         │+Coverage │         │(manuel) │
    └─────────┘         └─────────┘         └─────────┘
```

- Exécution automatique sur **main** et **merge requests**
- Tests avec base PostgreSQL dédiée
- Rapport de couverture de code

---

# 🎬 Démonstration

### Scénario de démonstration

1. Lancement de l'application avec Docker Compose
2. Ajout d'un projet Git via l'API
3. Visualisation de l'exécution du pipeline
4. Consultation des résultats et de l'empreinte carbone
5. Comparaison avec une exécution précédente

*Démonstration en direct...*

---

# 📈 Exemple de Résultats

<div style="display: flex; justify-content: space-around; margin: 30px 0;">
<div style="text-align: center; background: #e3f2fd; padding: 20px; border-radius: 10px;">
<div style="font-size: 2em; font-weight: bold; color: #1976d2;">0.446</div>
<div>minutes</div>
</div>
<div style="text-align: center; background: #e3f2fd; padding: 20px; border-radius: 10px;">
<div style="font-size: 2em; font-weight: bold; color: #1976d2;">128.88</div>
<div>Watts CPU</div>
</div>
<div style="text-align: center; background: #e3f2fd; padding: 20px; border-radius: 10px;">
<div style="font-size: 2em; font-weight: bold; color: #1976d2;">0.695</div>
<div>grammes CO2e</div>
</div>
</div>

**Décomposition :** Opérationnel 70% | Embarqué 30%

---

# 🚀 Perspectives d'Évolution

<div class="columns">
<div>

### Court terme
- Dashboard temps réel
- Alertes sur seuils carbone
- Support GitHub Actions
- Export des rapports PDF

</div>
<div>

### Long terme
- API intensité carbone temps réel
- ML pour prédiction de durée
- Recommandations d'optimisation
- Multi-cloud (AWS, Azure, GCP)

</div>
</div>

---

# ✅ Conclusion

### GreenTrack permet de :

- ✅ Mesurer l'empreinte carbone des pipelines CI/CD
- ✅ Exécuter les jobs de manière isolée et sécurisée
- ✅ Suivre l'évolution dans le temps
- ✅ Sensibiliser les équipes à l'impact environnemental

> **Impact :** Première étape vers un développement logiciel plus durable

---

<!-- _class: lead -->
<!-- _backgroundColor: #e8f5e9 -->

# ❓ Questions

## Merci de votre attention !

📧 khalil.benkhali@email.com
🔗 gitlab.com/khalil_benkhali/GreenTrack
