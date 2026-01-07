# Instructions de Test - GreenTrack

## ✅ Vérification que tout fonctionne

### 1. Backend API - Test

```bash
# Vérifier que l'API fonctionne
curl http://localhost:5000/api/projects

# Devrait retourner une liste de projets
```

### 2. Frontend - Test

**URL:** https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev

#### Page d'accueil (/)
- Devrait afficher les cartes de projets
- Bouton "Calculate Carbon Footprint" visible

#### Page Calculate (/calculate)
1. Entrez une URL Git: `https://gitlab.com/khalil_benkhali/test-1.git`
2. Le bouton "Calculate Carbon Footprint" devrait s'activer
3. Cliquez sur le bouton
4. Attendez ~30-60 secondes
5. Devrait rediriger vers la page d'historique

#### Page History (/project-history/{url})
- Affiche les graphiques d'évolution
- Affiche l'historique des exécutions
- Affiche les statistiques

### 3. Test Complet via API

```bash
# Ajouter un projet
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"'

# Attendre ~60 secondes

# Vérifier les résultats
curl http://localhost:5000/api/projects | jq '.'
```

## 🔧 Si ça ne marche pas

### Problème: Le bouton est désactivé

**Solution:**
1. Tapez quelque chose dans le champ URL
2. Le bouton devrait s'activer automatiquement
3. Si non, rafraîchissez la page (F5)

### Problème: Erreur lors du calcul

**Vérifier les logs:**
```bash
# Backend
docker-compose logs greentrack-api --tail 50

# Frontend  
docker-compose logs greentrack-frontend --tail 50
```

### Problème: Les graphiques ne s'affichent pas

**Solutions:**
1. Attendez 2-3 secondes après le chargement de la page
2. Rafraîchissez la page (F5)
3. Vérifiez la console du navigateur (F12)

### Problème: "Project Not Found"

**Cause:** Le projet n'a pas encore été calculé

**Solution:**
1. Retournez à `/calculate`
2. Entrez l'URL du projet
3. Cliquez sur "Calculate Carbon Footprint"
4. Attendez la fin du calcul

## 📊 Données de Test

### URLs de test disponibles:
```
https://gitlab.com/khalil_benkhali/test-1.git
```

### Projets existants dans la base:
```bash
curl http://localhost:5000/api/projects | jq '.[] | {id, name, url}'
```

## 🎯 Workflow Complet

```
1. Ouvrir: https://7220--...gitpod.dev
   ↓
2. Cliquer: "Calculate Carbon" dans le menu
   ↓
3. Entrer: https://gitlab.com/khalil_benkhali/test-1.git
   ↓
4. Cliquer: "Calculate Carbon Footprint"
   ↓
5. Attendre: Barre de progression visible
   ↓
6. Redirection automatique vers: /project-history/{url}
   ↓
7. Voir:
   - Graphique d'évolution du carbone
   - Graphiques CPU/Mémoire
   - Tableau d'historique
   - Statistiques
```

## 🐛 Debug

### Vérifier que les services tournent:
```bash
docker-compose ps
```

Tous les services doivent être "Up":
- greentrack-api
- greentrack-frontend
- greentrack-db
- prometheus
- grafana
- cadvisor
- dynamodb-local

### Redémarrer si nécessaire:
```bash
docker-compose restart greentrack-frontend
docker-compose restart greentrack-api
```

### Voir les logs en temps réel:
```bash
docker-compose logs -f greentrack-frontend
```

## ✅ Checklist de Fonctionnement

- [ ] Backend API répond sur port 5000
- [ ] Frontend accessible sur port 7220
- [ ] Page `/calculate` se charge
- [ ] Champ URL accepte du texte
- [ ] Bouton s'active quand URL est entrée
- [ ] Clic sur bouton lance le calcul
- [ ] Barre de progression s'affiche
- [ ] Redirection vers page d'historique
- [ ] Graphiques s'affichent
- [ ] Tableau d'historique visible
- [ ] Statistiques affichées

## 📞 Si Problème Persiste

1. **Vérifier les logs:**
   ```bash
   docker-compose logs greentrack-api | grep -i error
   docker-compose logs greentrack-frontend | grep -i error
   ```

2. **Reconstruire tout:**
   ```bash
   docker-compose down
   docker-compose build
   docker-compose up -d
   ```

3. **Vérifier la base de données:**
   ```bash
   docker-compose exec greentrack-db psql -U postgres -d greentrack -c "SELECT * FROM \"Projects\";"
   ```

## 🎉 Test de Succès

Si vous voyez ceci, tout fonctionne:

1. ✅ Page Calculate charge avec formulaire
2. ✅ Bouton s'active quand URL entrée
3. ✅ Calcul se lance (barre de progression)
4. ✅ Redirection automatique
5. ✅ Page History affiche:
   - Graphique ligne d'évolution carbone
   - Graphiques CPU/Mémoire
   - Tableau avec toutes les exécutions
   - Cartes de statistiques
   - Indicateurs de tendance (↑↓)

**Tout est prêt à utiliser!**
