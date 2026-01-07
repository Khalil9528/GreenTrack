# 🔧 Guide de Dépannage Rapide

## Problème: "Ça ne marche pas"

### ✅ Ce qui FONCTIONNE:

1. **Backend API** ✅
   ```bash
   curl http://localhost:5000/api/projects
   # Retourne des données JSON
   ```

2. **Frontend** ✅
   ```bash
   curl http://localhost:7220/
   # Retourne du HTML
   ```

3. **Base de données** ✅
   - Projets stockés
   - Pipelines enregistrées

### 🎯 Comment Utiliser

#### Méthode 1: Via l'Interface Web

1. **Ouvrir:** https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev

2. **Cliquer:** "Calculate Carbon" dans le menu de gauche

3. **Entrer URL:** 
   ```
   https://gitlab.com/khalil_benkhali/test-1.git
   ```

4. **Taper dans le champ** - Le bouton devrait s'activer

5. **Cliquer:** "Calculate Carbon Footprint"

6. **Attendre:** 30-60 secondes (barre de progression)

7. **Résultat:** Redirection automatique vers page d'historique

#### Méthode 2: Via API (Plus Fiable)

```bash
# 1. Lancer le calcul
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"'

# 2. Attendre 60 secondes

# 3. Voir les résultats
curl http://localhost:5000/api/projects | jq '.'

# 4. Voir l'historique dans le navigateur
# Aller sur: https://7220--...gitpod.dev/
# Cliquer sur le projet
```

### 🐛 Problèmes Courants

#### Problème: Le bouton reste grisé

**Cause:** Le binding Blazor n'est pas déclenché

**Solution:**
1. Tapez quelque chose dans le champ
2. Effacez et retapez l'URL
3. Ou utilisez la méthode API (plus fiable)

#### Problème: Erreur après avoir cliqué

**Vérifier:**
```bash
docker-compose logs greentrack-api --tail 20
```

**Solution:**
```bash
docker-compose restart greentrack-api
```

#### Problème: Graphiques ne s'affichent pas

**Cause:** Chart.js pas chargé ou données manquantes

**Solution:**
1. Rafraîchir la page (F5)
2. Attendre 2-3 secondes
3. Vérifier console navigateur (F12)

### 🚀 Solution Rapide: Utiliser l'API

Si l'interface web pose problème, utilisez directement l'API:

```bash
# Calculer le carbone
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"'

# Attendre 60 secondes...

# Voir les projets
curl http://localhost:5000/api/projects | jq '.[] | {id, name, url, pipelines: (.pipelines | length)}'

# Voir les pipelines
curl http://localhost:5000/api/pipelines | jq '.[] | {id, name, date: .runDate, carbon: .carbonKg}'
```

Puis ouvrez le navigateur pour voir les graphiques:
- Dashboard: https://7220--...gitpod.dev/
- Cliquez sur un projet pour voir l'évolution

### 📊 Vérifier que Tout Fonctionne

```bash
# 1. Services actifs?
docker-compose ps | grep Up

# 2. API répond?
curl -s http://localhost:5000/api/projects | jq 'length'

# 3. Frontend répond?
curl -s http://localhost:7220/ | grep "GreenTrack"

# 4. Base de données?
docker-compose exec greentrack-db psql -U postgres -d greentrack -c "SELECT COUNT(*) FROM \"Projects\";"
```

### 🔄 Redémarrage Complet

Si rien ne fonctionne:

```bash
# Arrêter tout
docker-compose down

# Reconstruire
docker-compose build

# Redémarrer
docker-compose up -d

# Attendre 10 secondes
sleep 10

# Vérifier
docker-compose ps
```

### ✅ Test Final

```bash
# Test complet
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"' && \
echo "✅ Calcul lancé! Attendez 60 secondes..." && \
sleep 60 && \
curl -s http://localhost:5000/api/pipelines | jq '.[-1] | {name, carbon: .carbonKg, date: .runDate}' && \
echo "✅ Résultat disponible!"
```

### 📱 Accès Frontend

**URL Principale:** https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev

**Pages:**
- `/` - Dashboard avec liste des projets
- `/calculate` - Formulaire de calcul
- `/pipelines` - Toutes les pipelines
- `/project-history/{url}` - Historique d'un projet

### 💡 Astuce

**Le plus fiable:**
1. Utilisez l'API pour calculer (curl)
2. Utilisez le navigateur pour voir les graphiques

**Commande complète:**
```bash
# Dans le terminal
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"'

# Puis dans le navigateur
# Ouvrir: https://7220--...gitpod.dev/
# Cliquer sur le projet "test-1"
# Voir les graphiques d'évolution
```

## 🎉 Confirmation que Ça Marche

Si vous voyez ça, tout est OK:

```bash
$ curl http://localhost:5000/api/projects | jq '.[0]'
{
  "id": 1,
  "name": "test-1",
  "url": "https://gitlab.com/khalil_benkhali/test-1.git",
  "pipelines": [...]
}
```

Et dans le navigateur:
- ✅ Dashboard affiche les projets
- ✅ Clic sur projet → page d'historique
- ✅ Graphiques visibles
- ✅ Tableau d'historique rempli

**Tout fonctionne!**
