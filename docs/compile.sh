#!/bin/bash

# Script to compile LaTeX documentation to PDF

echo "GreenTrack Documentation Compiler"
echo "=================================="
echo ""

# Check if pdflatex is installed
if ! command -v pdflatex &> /dev/null; then
    echo "❌ pdflatex not found!"
    echo ""
    echo "Please install LaTeX:"
    echo "  Ubuntu/Debian: sudo apt-get install texlive-full"
    echo "  macOS: brew install --cask mactex"
    echo ""
    echo "Or use an online compiler:"
    echo "  - Overleaf: https://www.overleaf.com/"
    echo "  - LaTeX.Online: https://latexonline.cc/"
    exit 1
fi

echo "✅ pdflatex found"
echo ""

# Compile
echo "📄 Compiling GreenTrack_Documentation.tex..."
pdflatex -interaction=nonstopmode GreenTrack_Documentation.tex > /dev/null 2>&1

if [ $? -ne 0 ]; then
    echo "❌ First pass failed"
    exit 1
fi

echo "✅ First pass complete"

# Second pass for TOC
echo "📄 Second pass (for table of contents)..."
pdflatex -interaction=nonstopmode GreenTrack_Documentation.tex > /dev/null 2>&1

if [ $? -ne 0 ]; then
    echo "❌ Second pass failed"
    exit 1
fi

echo "✅ Second pass complete"
echo ""

# Clean up auxiliary files
echo "🧹 Cleaning up..."
rm -f *.aux *.log *.out *.toc

echo "✅ PDF generated: GreenTrack_Documentation.pdf"
echo ""
echo "To view: make view"
