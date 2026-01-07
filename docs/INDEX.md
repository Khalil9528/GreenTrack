# GreenTrack Documentation Index

Welcome to the GreenTrack documentation! This index will help you find the information you need.

## 📚 Documentation Files

### 1. **GreenTrack_Documentation.tex** (Main Documentation)
**Format:** LaTeX  
**Pages:** ~30  
**Content:** Complete technical documentation with mathematical formulas, code examples, and detailed explanations.

**Sections:**
- Introduction and Overview
- System Architecture
- Core Services (PipelineService, DockerService, CarbonCalculationService)
- Carbon Calculation Model (with mathematical formulas)
- Database Schema
- API Endpoints
- Configuration
- Usage Examples
- Performance Considerations
- Troubleshooting
- Future Enhancements
- References and Appendix

**How to Use:**
```bash
cd docs
./compile.sh  # Requires LaTeX installation
# Or upload to Overleaf: https://www.overleaf.com/
```

---

### 2. **QUICK_REFERENCE.md** (Quick Start Guide)
**Format:** Markdown  
**Length:** Short  
**Content:** Essential information for getting started quickly.

**Includes:**
- System overview diagram
- Key component summaries
- Carbon calculation formulas
- API quick reference with cURL examples
- Database schema
- Common commands
- Troubleshooting tips
- Constants reference

**Best For:** Developers who need quick answers

---

### 3. **ARCHITECTURE.md** (Architecture Deep Dive)
**Format:** Markdown  
**Length:** Comprehensive  
**Content:** Detailed system architecture with ASCII diagrams.

**Includes:**
- System architecture overview
- Data flow diagrams
- Component interaction diagrams
- Database schema details
- Service dependencies
- Configuration flow
- Docker Compose network topology
- Monitoring stack
- Security considerations
- Performance characteristics
- Scalability considerations
- Extension points

**Best For:** Understanding how everything fits together

---

### 4. **README.md** (Documentation Guide)
**Format:** Markdown  
**Content:** How to build and use the documentation.

**Includes:**
- Prerequisites for LaTeX
- Build instructions
- Documentation structure overview
- Cleaning up generated files

---

## 🎯 Quick Navigation

### I want to...

#### **Understand the system quickly**
→ Start with **QUICK_REFERENCE.md**

#### **Learn how components interact**
→ Read **ARCHITECTURE.md**

#### **Get complete technical details**
→ Compile and read **GreenTrack_Documentation.pdf**

#### **Use the API**
→ See API section in **QUICK_REFERENCE.md** or **GreenTrack_Documentation.tex**

#### **Understand carbon calculations**
→ Carbon Calculation Model in **GreenTrack_Documentation.tex** (Section 4)

#### **Troubleshoot issues**
→ Troubleshooting sections in **QUICK_REFERENCE.md** or **GreenTrack_Documentation.tex**

#### **Extend the system**
→ Extension Points in **ARCHITECTURE.md**

---

## 📖 Reading Order Recommendations

### For New Users
1. **QUICK_REFERENCE.md** - Get familiar with basics
2. **ARCHITECTURE.md** - Understand the big picture
3. **GreenTrack_Documentation.pdf** - Deep dive into details

### For Developers
1. **ARCHITECTURE.md** - Understand system design
2. **GreenTrack_Documentation.pdf** - Learn implementation details
3. **QUICK_REFERENCE.md** - Keep handy for reference

### For Researchers
1. **GreenTrack_Documentation.pdf** Section 4 - Carbon calculation methodology
2. **ARCHITECTURE.md** - System design decisions
3. **GreenTrack_Documentation.pdf** Section 11 - References

---

## 🔑 Key Concepts

### Carbon Footprint Calculation
The system calculates carbon emissions using:
- **Operational Carbon:** From electricity consumption
- **Embodied Carbon:** From hardware manufacturing

Formula: `Total = (Power × Duration × PUE × Carbon Intensity) + (Manufacturing / Lifespan × Duration)`

See **GreenTrack_Documentation.tex** Section 4 for complete mathematical model.

### Pipeline Execution Flow
1. Clone Git repository
2. Detect changes
3. Execute pipeline in Docker
4. Monitor resources (CPU, Memory)
5. Calculate carbon footprint
6. Store results in database

See **ARCHITECTURE.md** for detailed flow diagrams.

### Resource Monitoring
Uses Docker Stats API to collect:
- CPU utilization (cores)
- Memory usage (bytes)
- Execution duration (minutes)

See **QUICK_REFERENCE.md** for interpretation guide.

---

## 🛠️ Tools and Commands

### Build Documentation
```bash
cd docs
./compile.sh
```

### View Quick Reference
```bash
cat QUICK_REFERENCE.md
```

### View Architecture
```bash
cat ARCHITECTURE.md
```

### Clean Up
```bash
make clean
```

---

## 📊 Documentation Statistics

| File | Format | Size | Sections | Best For |
|------|--------|------|----------|----------|
| GreenTrack_Documentation.tex | LaTeX | ~24KB | 13 | Complete reference |
| QUICK_REFERENCE.md | Markdown | ~5KB | 15 | Quick lookup |
| ARCHITECTURE.md | Markdown | ~12KB | 12 | System design |
| README.md | Markdown | ~3KB | 6 | Getting started |

---

## 🔗 External Resources

### Standards Referenced
- [Green Software Foundation](https://greensoftware.foundation/)
- [Cloud Carbon Footprint](https://www.cloudcarbonfootprint.org/)
- [Electricity Maps](https://app.electricitymaps.com/)

### Technologies Used
- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [Docker.DotNet](https://github.com/dotnet/Docker.DotNet)
- [PostgreSQL](https://www.postgresql.org/docs/)

---

## 📝 Contributing to Documentation

To update documentation:

1. **LaTeX Documentation:**
   - Edit `GreenTrack_Documentation.tex`
   - Rebuild: `./compile.sh`
   - Review PDF

2. **Markdown Documentation:**
   - Edit relevant `.md` file
   - Preview in any Markdown viewer
   - Commit changes

3. **Code Examples:**
   - Keep code examples up-to-date with actual implementation
   - Test all cURL commands
   - Verify output examples

---

## ❓ FAQ

**Q: Do I need LaTeX to read the documentation?**  
A: No, the Markdown files (QUICK_REFERENCE.md, ARCHITECTURE.md) contain most information. LaTeX is only needed for the complete PDF.

**Q: Which file should I read first?**  
A: Start with QUICK_REFERENCE.md for a quick overview.

**Q: Where are the API examples?**  
A: In QUICK_REFERENCE.md and GreenTrack_Documentation.tex Section 6.

**Q: How do I understand the carbon calculations?**  
A: See GreenTrack_Documentation.tex Section 4 for mathematical formulas and implementation.

**Q: Can I view the LaTeX without compiling?**  
A: Yes, upload to [Overleaf](https://www.overleaf.com/) for online viewing and editing.

---

## 📧 Support

For questions or issues:
1. Check the Troubleshooting sections
2. Review the FAQ above
3. Consult the relevant documentation file
4. Check the code comments in the source files

---

**Last Updated:** January 2026  
**Version:** 1.0  
**Maintained By:** GreenTrack Development Team
