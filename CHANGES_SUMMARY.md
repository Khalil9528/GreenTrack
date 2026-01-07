# GreenTrack Changes Summary

## Changes Implemented

### 1. ✅ Project Identification by URL

**Problem:** Each time a project was cloned, a new Project record was created, even for the same repository.

**Solution:** 
- Added unique index on `Project.Url` in the database
- Modified `PipelineService` to check if a project with the same URL already exists
- Reuses existing project ID when URL matches

**Files Changed:**
- `GreenTrack.Backend/Data/GreenTrackContext.cs` - Added unique index
- `GreenTrack.Backend/Services/PipelineService.cs` - Added project lookup logic
- `GreenTrack.Backend/Migrations/20260107165500_AddUniqueIndexOnProjectUrl.cs` - New migration

**Result:** Same URL = Same Project ID across multiple pipeline executions

---

### 2. ✅ Carbon Evolution Visualization

**Problem:** No way to visualize how carbon consumption evolves over time for a project.

**Solution:** Created comprehensive visualization system with:

#### New Pages:
1. **Home Page (/)** - Project dashboard
   - Lists all projects as cards
   - Shows execution count, total CO2, last run date
   - Click to view project details

2. **Project Details (/project/{id})** - Carbon evolution view
   - Carbon evolution line chart over time
   - CPU and Memory evolution charts
   - Statistics cards (total executions, total/avg CO2, duration)
   - Pipeline history table with trend indicators
   - Color-coded carbon levels (green/yellow/red)

#### New Components:
- `ProjectDetails.razor` - Main project detail page
- `carbonEvolution.js` - Chart.js visualization functions

#### Updated Components:
- `Home.razor` - Now shows project cards instead of simple text
- `NavMenu.razor` - Updated navigation with icons
- `App.razor` - Added Chart.js and Font Awesome CDN links

**Files Changed:**
- `GreenTrack.Frontend/Components/Pages/Home.razor` - Project dashboard
- `GreenTrack.Frontend/Components/Pages/ProjectDetails.razor` - New page
- `GreenTrack.Frontend/Components/Layout/NavMenu.razor` - Updated navigation
- `GreenTrack.Frontend/Components/App.razor` - Added scripts
- `GreenTrack.Frontend/wwwroot/js/carbonEvolution.js` - New visualization code

---

## How to Use

### 1. Add a Project (First Time)
```bash
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"'
```

**Result:** Creates new project with ID (e.g., ID=1)

### 2. Add Same Project Again
```bash
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"'
```

**Result:** Reuses existing project (ID=1), adds new pipeline execution

### 3. View in Frontend

**Access:** https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev

**Navigation:**
1. Home page shows all projects
2. Click on a project card
3. View carbon evolution charts
4. See pipeline history with trends

---

## Features

### Project Dashboard (Home)
- **Project Cards** with:
  - Project name and URL
  - Total executions count
  - Total CO2 emissions
  - Last execution date
  - Click to view details

### Project Details Page
- **Carbon Evolution Chart**
  - Line chart showing CO2 over time
  - X-axis: Execution dates
  - Y-axis: kg CO2e

- **Resource Evolution Charts**
  - CPU usage over time (Watts)
  - Memory usage over time (Watts)

- **Statistics Cards**
  - Total executions
  - Total CO2 (kg)
  - Average CO2 (kg)
  - Total duration (minutes)

- **Pipeline History Table**
  - Date, name, duration, CPU, memory, CO2
  - Trend indicators (↑ increase, ↓ decrease, - stable)
  - Color-coded carbon levels

---

## Technical Details

### Database Changes
```sql
-- New unique index
CREATE UNIQUE INDEX "IX_Projects_Url" ON "Projects" ("Url");
```

### Backend Logic
```csharp
// Check if project exists by URL
var existingProject = await context.Projects
    .FirstOrDefaultAsync(p => p.Url == gitUrl);

if (existingProject != null)
{
    projectId = existingProject.Id; // Reuse
}
else
{
    // Create new project
}
```

### Frontend Visualization
```javascript
// Carbon evolution chart
window.renderCarbonEvolution = function(labels, carbonData) {
    new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: 'Empreinte Carbone (kg CO2e)',
                data: carbonData,
                // ... styling
            }]
        }
    });
};
```

---

## Example Output

### Console Logs
```
📌 Projet existant trouvé : ID=1, URL=https://gitlab.com/khalil_benkhali/test-1.git
✅ Pipeline '.gitlab-ci.yml' terminée:
   Duration: 0.44 min
   CPU: 0.70 cores (160.18W)
   RAM: 526.60 MB (0.18W)
   Energy: 0.001158 kWh
   CO2: 0.000800 kg (operational: 0.000483, embodied: 0.000317)
```

### API Response
```json
{
  "id": 1,
  "name": "test-1",
  "url": "https://gitlab.com/khalil_benkhali/test-1.git",
  "createdAt": "2026-01-07T11:25:37.761772Z",
  "pipelines": [
    {
      "id": 4,
      "runDate": "2026-01-07T17:00:11.666447Z",
      "carbonKg": 0.0007999636984091627,
      "projectId": 1
    }
  ]
}
```

---

## Testing

### Verify Project Reuse
```bash
# Add project twice
curl -X POST http://localhost:5000/api/pipelines/add-from-git \
  -H "Content-Type: application/json" \
  -d '"https://gitlab.com/khalil_benkhali/test-1.git"'

# Check logs for "Projet existant trouvé"
docker-compose logs greentrack-api | grep "📌"

# Verify same project ID
curl http://localhost:5000/api/projects | jq '.[] | {id, url}'
```

### View Frontend
1. Open: https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev
2. Click on a project card
3. Verify charts render correctly
4. Check trend indicators in table

---

## Benefits

1. **Data Consistency**
   - Same repository = Same project record
   - Easier to track evolution over time
   - No duplicate projects

2. **Better Visualization**
   - See carbon trends at a glance
   - Identify optimization opportunities
   - Compare executions easily

3. **User Experience**
   - Intuitive project dashboard
   - Interactive charts
   - Clear trend indicators

---

## Next Steps

1. **Clean up old duplicate projects** (optional)
   ```sql
   -- Keep only the first project for each URL
   DELETE FROM "Projects" 
   WHERE "Id" NOT IN (
     SELECT MIN("Id") FROM "Projects" GROUP BY "Url"
   );
   ```

2. **Add more visualizations**
   - Duration trends
   - Cost analysis
   - Comparison between projects

3. **Export functionality**
   - Download charts as images
   - Export data to CSV
   - Generate reports

---

## Files Modified

### Backend
- `GreenTrack.Backend/Data/GreenTrackContext.cs`
- `GreenTrack.Backend/Services/PipelineService.cs`
- `GreenTrack.Backend/Migrations/20260107165500_AddUniqueIndexOnProjectUrl.cs`

### Frontend
- `GreenTrack.Frontend/Components/Pages/Home.razor`
- `GreenTrack.Frontend/Components/Pages/ProjectDetails.razor` (new)
- `GreenTrack.Frontend/Components/Layout/NavMenu.razor`
- `GreenTrack.Frontend/Components/App.razor`
- `GreenTrack.Frontend/wwwroot/js/carbonEvolution.js` (new)

---

**Date:** January 7, 2026  
**Status:** ✅ Complete and Tested
