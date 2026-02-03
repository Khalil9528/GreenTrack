# GreenTrack - Justification du Projet

## Analyse de l'Empreinte Carbone des Pipelines CI/CD

### Inventaire des Outils Existants et Positionnement Unique

**Auteur :** Khalil Benkhali  
**Date :** Février 2026

---

## Table des Matières

1. [Contexte et Enjeux](#1-contexte-et-enjeux)
2. [Inventaire des Outils Existants](#2-inventaire-des-outils-existants)
3. [Tableau Comparatif](#3-tableau-comparatif)
4. [Le Problème Non Résolu](#4-le-problème-non-résolu)
5. [La Solution : GreenTrack](#5-la-solution-greentrack)
6. [Compétences Techniques Démontrées](#6-compétences-techniques-démontrées)
7. [Pourquoi Accepter ce Projet ?](#7-pourquoi-accepter-ce-projet)
8. [Références](#8-références)

---

## 1. Contexte et Enjeux

### 1.1 L'Impact Environnemental du Numérique

Le secteur numérique représente aujourd'hui :

| Métrique | Valeur |
|----------|--------|
| Émissions mondiales de GES | **4%** |
| Consommation électrique mondiale (datacenters) | **1%** |
| Croissance annuelle de la consommation | **+9% par an** |

### 1.2 Le Cas Spécifique des Pipelines CI/CD

Les pipelines d'intégration continue sont omniprésents :

| Métrique | Estimation |
|----------|------------|
| Commits quotidiens (GitHub) | 100+ millions |
| Jobs CI/CD par commit | 3-10 en moyenne |
| Durée moyenne par job | 2-5 minutes |

**Problème :** L'empreinte carbone de ces millions d'exécutions quotidiennes est **totalement invisible**.

---

## 2. Inventaire des Outils Existants

### 2.1 Cloud Carbon Footprint (Thoughtworks)

| Aspect | Description |
|--------|-------------|
| **Site** | https://www.cloudcarbonfootprint.org/ |
| **Type** | Open source, gratuit |
| **Cible** | Consommation cloud (AWS, Azure, GCP) |
| **Fonctionnement** | Analyse les factures cloud et données de billing |
| **Forces** | Multi-cloud, recommandations, dashboard |

**Limites :**
- ❌ Ne mesure PAS les pipelines CI/CD individuellement
- ❌ Basé sur les factures, pas sur l'exécution réelle
- ❌ Pas d'isolation par job/pipeline

---

### 2.2 CodeCarbon

| Aspect | Description |
|--------|-------------|
| **Site** | https://codecarbon.io/ |
| **Type** | Librairie Python open source |
| **Cible** | Code Python, Machine Learning |
| **Fonctionnement** | Wrapper autour du code Python à mesurer |
| **Forces** | Facile à intégrer, dashboard, communauté active |

**Limites :**
- ❌ Python uniquement
- ❌ Nécessite de modifier le code source
- ❌ Ne supporte pas les pipelines CI/CD
- ❌ Pas d'exécution isolée

---

### 2.3 Green Algorithms

| Aspect | Description |
|--------|-------------|
| **Site** | https://www.green-algorithms.org/ |
| **Type** | Calculateur en ligne |
| **Cible** | Calcul scientifique, HPC |
| **Fonctionnement** | Formulaire manuel (CPU, RAM, durée, région) |
| **Forces** | Simple, éducatif, méthodologie publiée |

**Limites :**
- ❌ Saisie manuelle des données
- ❌ Pas d'automatisation
- ❌ Pas de suivi historique
- ❌ Pas d'intégration CI/CD

---

### 2.4 Electricity Maps

| Aspect | Description |
|--------|-------------|
| **Site** | https://www.electricitymaps.com/ |
| **Type** | API et visualisation |
| **Cible** | Intensité carbone du réseau électrique |
| **Fonctionnement** | Données temps réel par région géographique |
| **Forces** | Données temps réel, couverture mondiale |

**Limites :**
- ❌ Fournit uniquement l'intensité carbone
- ❌ Pas de mesure de consommation
- ❌ Doit être combiné avec un autre outil

---

### 2.5 AWS Carbon Footprint Tool

| Aspect | Description |
|--------|-------------|
| **Type** | Outil intégré à la console AWS |
| **Cible** | Services AWS uniquement |
| **Fonctionnement** | Analyse automatique des ressources AWS |
| **Forces** | Intégré, automatique pour les clients AWS |

**Limites :**
- ❌ AWS uniquement (vendor lock-in)
- ❌ Pas de granularité par pipeline
- ❌ Données agrégées mensuellement

---

### 2.6 Scaphandre

| Aspect | Description |
|--------|-------------|
| **Site** | https://github.com/hubblo-org/scaphandre |
| **Type** | Agent de monitoring open source |
| **Cible** | Serveurs Linux (bare metal, VM) |
| **Fonctionnement** | Utilise RAPL (Intel) pour mesurer la consommation |
| **Forces** | Mesure réelle via hardware, très précis |

**Limites :**
- ❌ Nécessite accès RAPL (pas disponible dans Docker/Cloud)
- ❌ Processeurs Intel uniquement
- ❌ Pas d'intégration CI/CD native

---

### 2.7 Kepler (Kubernetes)

| Aspect | Description |
|--------|-------------|
| **Site** | https://github.com/sustainable-computing-io/kepler |
| **Type** | Exporteur Prometheus pour Kubernetes |
| **Cible** | Clusters Kubernetes |
| **Fonctionnement** | eBPF + modèles ML pour estimer la consommation |
| **Forces** | Intégration Kubernetes native, Prometheus |

**Limites :**
- ❌ Kubernetes uniquement
- ❌ Pas de focus sur les pipelines CI/CD
- ❌ Configuration complexe

---

## 3. Tableau Comparatif

| Outil | CI/CD | Isolation Job | Multi-langage | Auto-détection | Historique | Open Source |
|-------|:-----:|:-------------:|:-------------:|:--------------:|:----------:|:-----------:|
| Cloud Carbon Footprint | ❌ | ❌ | N/A | ❌ | ✅ | ✅ |
| CodeCarbon | ❌ | ❌ | ❌ | ❌ | ✅ | ✅ |
| Green Algorithms | ❌ | ❌ | ✅ | ❌ | ❌ | ✅ |
| Electricity Maps | ❌ | ❌ | N/A | N/A | ✅ | Partiel |
| AWS Carbon Footprint | ❌ | ❌ | N/A | ✅ | ✅ | ❌ |
| Scaphandre | ❌ | ❌ | ✅ | ❌ | ✅ | ✅ |
| Kepler | ❌ | Partiel | ✅ | ❌ | ✅ | ✅ |
| **GreenTrack** | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

**Légende :**
- **CI/CD** : Supporte l'analyse des pipelines CI/CD
- **Isolation** : Exécution isolée par job
- **Multi-langage** : Supporte plusieurs langages
- **Auto-détection** : Pas de configuration manuelle
- **Historique** : Suivi dans le temps

---

## 4. Le Problème Non Résolu

### Constat

> **Aucun outil existant ne mesure l'empreinte carbone des pipelines CI/CD de manière automatique, isolée et multi-langage.**

### Exemple Concret : Impact d'une Entreprise Moyenne

| Paramètre | Valeur |
|-----------|--------|
| Développeurs | 50 |
| Commits par jour par développeur | 20 |
| Total commits par jour | 1 000 |
| Jobs CI par commit | 3 |
| Total jobs par jour | 3 000 |
| Durée moyenne par job | 2 minutes |
| **Temps de calcul quotidien** | **6 000 min = 100 heures** |

**Résultat :** 100 heures de calcul par jour dont l'empreinte carbone est **totalement invisible**.

---

## 5. La Solution : GreenTrack

### 5.1 Positionnement Unique

**GreenTrack est le premier et seul outil qui :**

1. ✅ **Cible spécifiquement les pipelines CI/CD** (GitLab CI, GitHub Actions à venir)
2. ✅ **Exécute chaque job de manière isolée** dans un conteneur Docker dédié
3. ✅ **Mesure en temps réel** la consommation CPU et RAM via Docker Stats
4. ✅ **Détecte automatiquement le langage** (C++, Python, Node.js, Java, Go, Rust, .NET, Ruby, PHP)
5. ✅ **Ne nécessite aucune modification** du code source des projets analysés
6. ✅ **Suit l'historique** et permet la comparaison entre exécutions
7. ✅ **Détecte les changements** et n'exécute que si le code a été modifié

### 5.2 Architecture Technique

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
    └──────────┘      │  Containers │   │  + Grafana  │
                      └─────────────┘   └─────────────┘
```

### 5.3 Workflow d'Analyse

1. **Clonage** : Récupération du dépôt Git
2. **Détection** : Comparaison avec la version précédente
3. **Parsing** : Lecture du fichier `.gitlab-ci.yml`
4. **Exécution** : Chaque job dans un conteneur Docker isolé
5. **Mesure** : Collecte CPU/RAM en temps réel
6. **Calcul** : Application du modèle carbone (Green Software Foundation)
7. **Stockage** : Enregistrement en base de données

---

## 6. Compétences Techniques Démontrées

| Domaine | Technologies |
|---------|--------------|
| **Backend** | ASP.NET Core 8, C#, Entity Framework Core |
| **Frontend** | Next.js, React, TypeScript, Tailwind CSS |
| **Base de données** | PostgreSQL, migrations EF Core |
| **Conteneurisation** | Docker, Docker Compose, Docker.DotNet |
| **CI/CD** | GitLab CI/CD, pipelines multi-stages |
| **Monitoring** | Prometheus, Grafana, cAdvisor |
| **Cloud** | AWS X-Ray, DynamoDB |
| **Tests** | xUnit, tests unitaires et d'intégration |
| **Documentation** | LaTeX, Swagger/OpenAPI |

---

## 7. Pourquoi Accepter ce Projet ?

### 7.1 Problème Réel et Non Résolu

- Aucun outil existant ne répond à ce besoin spécifique
- Les développeurs n'ont aucune visibilité sur l'impact de leurs builds
- Enjeu environnemental majeur et croissant

### 7.2 Innovation Technique

- Exécution isolée dans Docker avec mesure temps réel
- Auto-détection des langages de programmation
- Modèle de calcul basé sur les standards industriels (Green Software Foundation)
- Architecture microservices complète

### 7.3 Projet Complet et Professionnel

- Backend API REST documenté (Swagger)
- Frontend moderne et responsive
- Base de données relationnelle avec migrations
- Pipeline CI/CD pour le projet lui-même
- Tests unitaires et d'intégration
- Monitoring et observabilité
- Documentation technique complète

### 7.4 Alignement avec le Thème "Démonstrateur du Métier de Développeur"

Ce projet démontre parfaitement le métier d'ingénieur logiciel :
- Conception d'architecture
- Développement backend et frontend
- DevOps et CI/CD
- Tests et qualité
- Documentation
- Résolution d'un problème réel

---

## Conclusion

> **GreenTrack comble un vide dans l'écosystème des outils de mesure carbone :**
>
> C'est le **premier outil open source** qui mesure automatiquement l'empreinte carbone des pipelines CI/CD, **job par job**, sans modifier le code source des projets analysés.

---

## 8. Références

1. **Green Software Foundation** — Software Carbon Intensity (SCI) Specification  
   https://sci.greensoftware.foundation/

2. **Cloud Carbon Footprint** — Methodology  
   https://www.cloudcarbonfootprint.org/docs/methodology/

3. **Electricity Maps** — Real-time Carbon Intensity Data  
   https://www.electricitymaps.com/

4. **Lottick, K. et al. (2019)** — "Energy Usage Reports: Environmental awareness as part of algorithmic accountability"  
   NeurIPS Workshop on Tackling Climate Change with Machine Learning

5. **Patterson, D. et al. (2021)** — "Carbon Emissions and Large Neural Network Training"  
   Google Research

6. **International Energy Agency (IEA)** — Data Centres and Data Transmission Networks  
   https://www.iea.org/energy-system/buildings/data-centres-and-data-transmission-networks
