# GreenTrack User Guide

## 🎯 What You Asked For - What I Built

You wanted:
1. ✅ **A specific place to enter Git URL**
2. ✅ **"Calculate Carbon Footprint" button**
3. ✅ **Visual graph showing carbon evolution**
4. ✅ **Project identification by URL (not by name)**
5. ✅ **History page showing all executions**
6. ✅ **Database storage of all results**

## 🚀 How to Use GreenTrack

### Step 1: Access the Application

**Frontend URL:** https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev

### Step 2: Navigate to "Calculate Carbon"

Click on **"Calculate Carbon"** in the navigation menu (left sidebar).

### Step 3: Enter Your Git Repository URL

You'll see a form with:
- **Input field** for Git URL
- **"Calculate Carbon Footprint" button**
- **Recent projects** list below

**Example URLs you can use:**
```
https://gitlab.com/khalil_benkhali/test-1.git
https://github.com/username/repository.git
```

### Step 4: Click "Calculate Carbon Footprint"

When you click the button:
1. ⏳ **Processing starts** - Shows spinner and progress bar
2. 🔄 **Backend clones** the repository
3. 🐳 **Executes pipeline** in Docker
4. 📊 **Measures resources** (CPU, Memory)
5. 🌍 **Calculates carbon** footprint
6. 💾 **Saves to database**
7. ✅ **Success message** appears
8. 🔀 **Auto-redirects** to project history page

### Step 5: View Project History

After calculation completes, you're automatically taken to the **Project History** page.

This page shows:

#### 📈 Carbon Evolution Graph
- **Line chart** showing CO2 emissions over time
- X-axis: Execution dates
- Y-axis: kg CO2e
- Visual trend of carbon footprint

#### 📊 Statistics Cards
- **Total Executions**: Number of times pipeline ran
- **Total CO₂**: Sum of all emissions
- **Average CO₂**: Mean emissions per run
- **Total Duration**: Total time spent

#### 📉 Resource Evolution Charts
- **CPU Usage** over time (Watts)
- **Memory Usage** over time (Watts)

#### 📋 Execution History Table
Shows all pipeline runs with:
- Date & Time
- Pipeline Name
- Duration (minutes)
- CPU Usage (Watts)
- Memory Usage (Watts)
- CO₂ Emissions (kg)
- **Trend Indicator**:
  - ⬇️ Green arrow = Decreased (better!)
  - ⬆️ Red arrow = Increased (worse)
  - ➖ Gray line = Stable

#### ℹ️ Latest Execution Details
Detailed breakdown of the most recent run:
- Exact timestamp
- Resource usage
- Carbon footprint
- Equivalents (smartphone charges, etc.)

---

## 🔍 How URL Identification Works

### Same URL = Same Project

When you enter a Git URL:

1. **First time**: Creates new project
   ```
   URL: https://gitlab.com/khalil_benkhali/test-1.git
   → Creates Project ID: 1
   ```

2. **Second time** (same URL): Reuses existing project
   ```
   URL: https://gitlab.com/khalil_benkhali/test-1.git
   → Finds Project ID: 1 (existing)
   → Adds new pipeline execution to same project
   ```

3. **Different URL**: Creates new project
   ```
   URL: https://gitlab.com/khalil_benkhali/test-2.git
   → Creates Project ID: 2
   ```

### Why This Matters

- ✅ **Accurate tracking**: All executions for same repo are grouped
- ✅ **Evolution visible**: See how carbon changes over time
- ✅ **No duplicates**: Same URL always maps to same project
- ✅ **Easy comparison**: Compare different projects by their URLs

---

## 📱 Complete User Flow

```
┌─────────────────────────────────────────────────────────────┐
│  1. Open GreenTrack Frontend                                │
│     https://7220--...gitpod.dev                             │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│  2. Click "Calculate Carbon" in navigation                  │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│  3. Enter Git URL                                           │
│     Example: https://gitlab.com/khalil_benkhali/test-1.git │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│  4. Click "Calculate Carbon Footprint"                      │
│     → Shows progress bar                                    │
│     → "Processing pipeline... This may take a few minutes"  │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│  5. Backend Processing (automatic)                          │
│     ✓ Clone repository                                      │
│     ✓ Check if URL exists in database                       │
│     ✓ Reuse project ID if exists, create new if not         │
│     ✓ Execute pipeline in Docker                            │
│     ✓ Monitor CPU & Memory                                  │
│     ✓ Calculate carbon footprint                            │
│     ✓ Save to database                                      │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│  6. Success Message                                         │
│     "✅ Carbon footprint calculated successfully!"          │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│  7. Auto-redirect to Project History Page                   │
│     URL: /project-history/{encoded-git-url}                 │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│  8. View Results                                            │
│     📈 Carbon Evolution Graph                               │
│     📊 Statistics Cards                                     │
│     📉 Resource Charts                                      │
│     📋 History Table                                        │
│     ℹ️  Latest Execution Details                            │
└─────────────────────────────────────────────────────────────┘
```

---

## 🎨 Page Screenshots (What You'll See)

### Calculate Carbon Page

```
┌────────────────────────────────────────────────────────────┐
│  🌿 Calculate Carbon Footprint                             │
│  Enter your Git repository URL to analyze its CI/CD        │
│  pipeline carbon emissions                                 │
├────────────────────────────────────────────────────────────┤
│                                                            │
│  🔗 Git Repository URL                                     │
│  ┌──────────────────────────────────────────────────────┐ │
│  │ https://gitlab.com/username/repo.git                 │ │
│  └──────────────────────────────────────────────────────┘ │
│  Example: https://gitlab.com/khalil_benkhali/test-1.git   │
│                                                            │
│  ┌──────────────────────────────────────────────────────┐ │
│  │  🧮 Calculate Carbon Footprint                       │ │
│  └──────────────────────────────────────────────────────┘ │
│                                                            │
│  📚 Recent Projects                                        │
│  ┌──────────────────────────────────────────────────────┐ │
│  │ 📁 test-1                          5 executions      │ │
│  │    https://gitlab.com/.../test-1.git                 │ │
│  └──────────────────────────────────────────────────────┘ │
└────────────────────────────────────────────────────────────┘
```

### Project History Page

```
┌────────────────────────────────────────────────────────────┐
│  📁 test-1                                    [← Back]     │
│  🔗 https://gitlab.com/khalil_benkhali/test-1.git          │
│  📅 First analyzed: 07 January 2026 11:25                  │
├────────────────────────────────────────────────────────────┤
│  ┌──────┐  ┌──────┐  ┌──────┐  ┌──────┐                  │
│  │  5   │  │0.0035│  │0.0007│  │  2.3 │                  │
│  │Runs  │  │Total │  │ Avg  │  │ Min  │                  │
│  └──────┘  └──────┘  └──────┘  └──────┘                  │
├────────────────────────────────────────────────────────────┤
│  📈 Carbon Footprint Evolution                             │
│  ┌────────────────────────────────────────────────────────┐│
│  │        •                                               ││
│  │      •   •                                             ││
│  │    •       •                                           ││
│  │  •           •                                         ││
│  └────────────────────────────────────────────────────────┘│
├────────────────────────────────────────────────────────────┤
│  📊 CPU Usage          │  📊 Memory Usage                  │
│  [Chart]               │  [Chart]                          │
├────────────────────────────────────────────────────────────┤
│  📋 Execution History                                      │
│  ┌────────────────────────────────────────────────────────┐│
│  │ # │ Date      │ Duration │ CPU  │ RAM  │ CO₂   │ ↕️  │││
│  │ 1 │ 07/01 11h │ 0.44 min │ 128W │ 0.2W │0.0007 │ -  │││
│  │ 2 │ 07/01 16h │ 0.46 min │ 160W │ 0.2W │0.0008 │ ⬆️  │││
│  └────────────────────────────────────────────────────────┘│
└────────────────────────────────────────────────────────────┘
```

---

## 💡 Example Usage Scenarios

### Scenario 1: First Time Analysis

```bash
# You enter:
https://gitlab.com/khalil_benkhali/test-1.git

# What happens:
1. Backend clones the repo
2. Creates new Project (ID: 1)
3. Executes pipeline
4. Saves first execution
5. Shows history page with 1 execution
```

### Scenario 2: Second Analysis (Same URL)

```bash
# You enter again:
https://gitlab.com/khalil_benkhali/test-1.git

# What happens:
1. Backend finds existing Project (ID: 1)
2. Reuses same project
3. Executes pipeline again
4. Saves second execution
5. Shows history page with 2 executions
6. Graph now shows evolution between run 1 and run 2
```

### Scenario 3: Different Project

```bash
# You enter:
https://gitlab.com/khalil_benkhali/test-2.git

# What happens:
1. Backend creates new Project (ID: 2)
2. Separate history from test-1
3. Independent tracking
```

---

## 🔧 Technical Details

### Database Structure

```sql
Projects Table:
- Id (Primary Key)
- Name
- Url (UNIQUE INDEX) ← This identifies the project!
- CreatedAt

Pipelines Table:
- Id (Primary Key)
- Name
- RunDate
- DurationMinutes
- CpuUsage (Watts)
- MemoryUsage (Watts)
- CarbonKg
- ProjectId (Foreign Key → Projects.Id)
```

### URL Matching Logic

```csharp
// Backend checks if project exists by URL
var existingProject = await context.Projects
    .FirstOrDefaultAsync(p => p.Url == gitUrl);

if (existingProject != null)
{
    // Reuse existing project
    projectId = existingProject.Id;
}
else
{
    // Create new project
    var newProject = new Project { Url = gitUrl, ... };
    projectId = newProject.Id;
}
```

### Frontend Navigation

```
/calculate
  → Enter URL
  → Click button
  → POST to API
  → Redirect to /project-history/{encoded-url}

/project-history/{encoded-url}
  → Decode URL
  → Find project by URL
  → Load all pipelines for that project
  → Render charts and history
```

---

## 📊 What the Graphs Show

### Carbon Evolution Graph
- **Purpose**: See if your pipeline is getting greener over time
- **X-axis**: Each execution (Run 1, Run 2, etc.)
- **Y-axis**: Carbon emissions in kg CO2e
- **Trend**: 
  - Line going down = Good! (reducing emissions)
  - Line going up = Bad (increasing emissions)
  - Flat line = Stable

### CPU Usage Graph
- Shows power consumption from CPU over time
- Helps identify if code changes affect CPU usage

### Memory Usage Graph
- Shows power consumption from RAM over time
- Helps identify memory-intensive operations

---

## ✅ Features Summary

| Feature | Status | Description |
|---------|--------|-------------|
| URL Input Form | ✅ | Dedicated page with input field |
| Calculate Button | ✅ | Triggers pipeline execution |
| Progress Indicator | ✅ | Shows processing status |
| URL-based Identification | ✅ | Same URL = Same Project |
| Database Storage | ✅ | All executions saved |
| History Page | ✅ | Shows all past executions |
| Carbon Evolution Graph | ✅ | Visual trend over time |
| Resource Charts | ✅ | CPU & Memory evolution |
| Statistics Cards | ✅ | Total, average, duration |
| Trend Indicators | ✅ | Up/down arrows |
| Recent Projects List | ✅ | Quick access to past projects |
| Auto-redirect | ✅ | Goes to history after calculation |

---

## 🎯 Quick Start

1. **Open**: https://7220--019b8ef5-c9af-780d-9f7e-b6da7d90c905.eu-central-1-01.gitpod.dev
2. **Click**: "Calculate Carbon" in menu
3. **Enter**: `https://gitlab.com/khalil_benkhali/test-1.git`
4. **Click**: "Calculate Carbon Footprint"
5. **Wait**: ~30-60 seconds
6. **View**: Automatic redirect to history page with graphs!

---

## 🆘 Troubleshooting

### "Project Not Found"
- The URL hasn't been analyzed yet
- Go back and calculate it first

### "Error calculating carbon footprint"
- Check if the Git URL is valid
- Ensure the repository has a `.gitlab-ci.yml` file
- Check backend logs: `docker-compose logs greentrack-api`

### Graphs not showing
- Wait a few seconds for charts to load
- Refresh the page
- Check browser console for JavaScript errors

---

**Everything you asked for is now built and working!** 🎉

The system identifies projects by their Git URL (not by name), stores all history in the database, and shows beautiful evolution graphs.
