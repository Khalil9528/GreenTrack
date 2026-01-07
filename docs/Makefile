# Makefile for LaTeX documentation

MAIN = GreenTrack_Documentation
TEX = $(MAIN).tex
PDF = $(MAIN).pdf

.PHONY: all clean view

all: $(PDF)

$(PDF): $(TEX)
	pdflatex $(TEX)
	pdflatex $(TEX)  # Run twice for TOC

clean:
	rm -f *.aux *.log *.out *.toc *.pdf

view: $(PDF)
	xdg-open $(PDF) || open $(PDF) || start $(PDF)

help:
	@echo "Available targets:"
	@echo "  all    - Build the PDF (default)"
	@echo "  clean  - Remove generated files"
	@echo "  view   - Open the PDF"
	@echo "  help   - Show this help message"
