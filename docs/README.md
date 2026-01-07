# GreenTrack Documentation

This directory contains comprehensive LaTeX documentation for the GreenTrack project.

## Contents

- **GreenTrack_Documentation.tex** - Main LaTeX source file with complete technical documentation

## Building the PDF

### Prerequisites

Install LaTeX distribution:

**Ubuntu/Debian:**
```bash
sudo apt-get install texlive-full
```

**macOS:**
```bash
brew install --cask mactex
```

**Windows:**
Download and install [MiKTeX](https://miktex.org/download)

### Compile

Using Make:
```bash
cd docs
make
```

Or manually:
```bash
pdflatex GreenTrack_Documentation.tex
pdflatex GreenTrack_Documentation.tex  # Run twice for table of contents
```

### View PDF

```bash
make view
```

Or open `GreenTrack_Documentation.pdf` directly.

## Documentation Structure

1. **Introduction** - Overview and key features
2. **System Architecture** - Component diagram and layers
3. **Core Services** - Detailed service documentation
   - PipelineService
   - DockerService
   - CarbonCalculationService
4. **Carbon Calculation Model** - Mathematical formulas and implementation
5. **Database Schema** - Entity relationships and table definitions
6. **API Endpoints** - REST API documentation
7. **Configuration** - Docker Compose and environment setup
8. **Usage Examples** - Practical examples with cURL
9. **Performance Considerations** - Optimization and scalability
10. **Troubleshooting** - Common issues and solutions
11. **Future Enhancements** - Planned features
12. **References** - Standards and resources
13. **Appendix** - Constants and glossary

## Key Sections

### Carbon Calculation

The documentation includes detailed mathematical formulas for:
- CPU power consumption (linear interpolation model)
- Memory power consumption
- Storage and network power
- PUE (Power Usage Effectiveness)
- Operational carbon emissions
- Embodied carbon (manufacturing emissions)

### Code Examples

All major components include C# code listings with syntax highlighting:
- Change detection algorithm
- Docker stats collection
- Carbon calculation implementation
- Database queries

### API Reference

Complete REST API documentation with:
- Request/response examples
- JSON schemas
- cURL commands

## Cleaning Up

Remove generated files:
```bash
make clean
```

## Online Viewing

If you don't have LaTeX installed, you can:

1. Upload the `.tex` file to [Overleaf](https://www.overleaf.com/)
2. Use an online LaTeX compiler like [LaTeX.Online](https://latexonline.cc/)

## Contributing

To update the documentation:

1. Edit `GreenTrack_Documentation.tex`
2. Rebuild: `make`
3. Review the PDF
4. Commit changes

## License

This documentation is part of the GreenTrack project.
