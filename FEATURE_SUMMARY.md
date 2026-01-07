# ✅ Feature Complete: URL-Based Carbon Footprint Calculator

## What Was Built

### 1. 🧮 Calculate Carbon Page (`/calculate`)

**Features:**
- ✅ Input field for Git repository URL
- ✅ "Calculate Carbon Footprint" button
- ✅ Progress indicator during processing
- ✅ Success/error messages
- ✅ Recent projects list for quick access
- ✅ Auto-redirect to history page after calculation

**Location:** `/calculate` in navigation menu

---

### 2. 📊 Project History Page (`/project-history/{url}`)

**Features:**
- ✅ **Identified by URL** (not by name!)
- ✅ Carbon evolution line chart
- ✅ CPU usage evolution chart
- ✅ Memory usage evolution chart
- ✅ Statistics cards (total runs, CO2, duration)
- ✅ Complete execution history table
- ✅ Trend indicators (↑↓)
- ✅ Latest execution details
- ✅ Color-coded carbon levels

**Access:** Automatic redirect after calculation, or click on recent projects

---

## How It Works

### Step-by-Step Flow

```
1. User enters Git URL
   ↓
2. Clicks "Calculate Carbon Footprint"
   ↓
3. Backend processes:
   - Clones repository
   - Checks if URL exists in database
   - Reuses project ID if URL matches
   - Creates new project if URL is new
   - Executes pipeline in Docker
   - Monitors CPU & Memory
   - Calculates carbon footprint
   ↓
4. Saves to database
   ↓
5. Auto-redirects to history page
   ↓
6. Shows:
   - All executions for that URL
   - Evolution graphs
   - Trends over time
```

---

## Key Feature: URL-Based Identification

### Same URL = Same Project

```
First time:
URL: https://gitlab.com/user/repo.git
→ Creates Project ID: 1
→ Execution #1 saved

Second time (same URL):
URL: https://gitlab.com/user/repo.git
→ Finds Project ID: 1 (existing)
→ Execution #2 saved
→ Graph shows evolution from #1 to #2

Third time (same URL):
URL: https://gitlab.com/user/repo.git
→ Finds Project ID: 1 (existing)
→ Execution #3 saved
→ Graph shows evolution across all 3 runs
```

### Different URL = Different Project

```
Different URL:
URL: https://gitlab.com/user/other-repo.git
→ Creates Project ID: 2
→ Separate tracking
→ Independent history
```

---

## Visual Components

### 📈 Carbon Evolution Graph
- Line chart showing CO2 emissions over time
- X-axis: Execution number and date
- Y-axis: kg CO2e
- Visual trend: up/down/stable

### 📊 Resource Charts
- CPU usage evolution (Watts)
- Memory usage evolution (Watts)
- Side-by-side comparison

### 📋 History Table
- Date & Time
- Pipeline name
- Duration
- CPU usage
- Memory usage
- CO2 emissions
- Trend indicator (↑↓➖)

### 📌 Statistics Cards
- Total executions
- Total CO2
- Average CO2
- Total duration

---

## Access URLs

**Frontend:** https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev

**Pages:**
- `/` - Dashboard (home)
- `/calculate` - Calculate carbon footprint
- `/project-history/{encoded-url}` - View project history
- `/pipelines` - All pipelines view

---

## Example Usage

### Calculate Carbon for a Project

1. Go to: https://7220--...gitpod.dev/calculate
2. Enter: `https://gitlab.com/khalil_benkhali/test-1.git`
3. Click: "Calculate Carbon Footprint"
4. Wait: ~30-60 seconds
5. View: Automatic redirect to history page

### View Evolution

After multiple executions of the same URL:
- Graph shows trend line
- Table shows all runs
- Arrows indicate if carbon increased/decreased
- Statistics show totals and averages

---

## Technical Implementation

### Backend Changes
- ✅ URL uniqueness constraint in database
- ✅ Project lookup by URL before creation
- ✅ Reuse existing project ID when URL matches

### Frontend Pages
- ✅ `CalculateCarbon.razor` - Input form and calculation
- ✅ `ProjectHistory.razor` - History and graphs
- ✅ `carbonEvolution.js` - Chart rendering

### Database
```sql
Projects:
  - Url (UNIQUE INDEX) ← Key identifier!
  - Id, Name, CreatedAt

Pipelines:
  - ProjectId (FK to Projects)
  - RunDate, CarbonKg, CpuUsage, MemoryUsage
```

---

## Files Created/Modified

### New Files
- `GreenTrack.Frontend/Components/Pages/CalculateCarbon.razor`
- `GreenTrack.Frontend/Components/Pages/ProjectHistory.razor`
- `GreenTrack.Frontend/wwwroot/js/carbonEvolution.js`
- `GreenTrack.Backend/Migrations/20260107165500_AddUniqueIndexOnProjectUrl.cs`

### Modified Files
- `GreenTrack.Backend/Data/GreenTrackContext.cs`
- `GreenTrack.Backend/Services/PipelineService.cs`
- `GreenTrack.Frontend/Components/Layout/NavMenu.razor`
- `GreenTrack.Frontend/Components/Pages/Home.razor`
- `GreenTrack.Frontend/Components/App.razor`

---

## Testing

### Test Scenario 1: New Project
```bash
# Enter URL in form
https://gitlab.com/khalil_benkhali/test-1.git

# Expected:
✓ Creates new project
✓ Executes pipeline
✓ Shows history with 1 execution
✓ Graph shows single point
```

### Test Scenario 2: Existing Project
```bash
# Enter same URL again
https://gitlab.com/khalil_benkhali/test-1.git

# Expected:
✓ Finds existing project
✓ Adds new execution
✓ Shows history with 2 executions
✓ Graph shows evolution line
✓ Trend indicator appears
```

### Test Scenario 3: Different Project
```bash
# Enter different URL
https://gitlab.com/khalil_benkhali/test-2.git

# Expected:
✓ Creates separate project
✓ Independent history
✓ Separate graphs
```

---

## Success Criteria ✅

| Requirement | Status | Implementation |
|-------------|--------|----------------|
| Input field for Git URL | ✅ | `/calculate` page |
| Calculate button | ✅ | Triggers API call |
| Carbon footprint result | ✅ | Shown in history page |
| Evolution graph | ✅ | Line chart with Chart.js |
| URL-based identification | ✅ | Unique index on URL |
| History storage | ✅ | PostgreSQL database |
| Multiple executions tracking | ✅ | All saved with ProjectId |
| Visual trends | ✅ | Graphs + trend indicators |

---

## 🎉 Everything You Asked For Is Complete!

✅ Specific place to enter Git URL  
✅ "Calculate Carbon Footprint" button  
✅ Visual graph showing evolution  
✅ Project identified by URL (not name)  
✅ History page with all executions  
✅ Database storage  
✅ Automatic navigation  
✅ Beautiful UI with charts  

**Ready to use!**
