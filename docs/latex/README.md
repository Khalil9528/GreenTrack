# Documentation LaTeX - GreenTrack

## Structure des fichiers

```
docs/latex/
├── main.tex                    # Document principal
├── sections/
│   ├── page_garde.tex          # Page de garde
│   ├── introduction.tex        # Chapitre 1 : Introduction
│   ├── etat_art.tex            # Chapitre 2 : État de l'art
│   ├── situation_initiale.tex  # Chapitre 3 : Situation initiale
│   ├── actions_realisees.tex   # Chapitre 4 : Actions réalisées
│   ├── situation_finale.tex    # Chapitre 5 : Situation finale
│   ├── conclusion.tex          # Chapitre 6 : Conclusion
│   ├── annexes.tex             # Annexes
│   ├── glossaire.tex           # Glossaire
│   └── bibliographie.tex       # Bibliographie et webographie
├── figures/                    # Dossier pour les images
└── README.md                   # Ce fichier
```

## Prérequis

Pour compiler ce document, vous avez besoin de :

- Une distribution LaTeX (TeX Live, MiKTeX, ou MacTeX)
- Les packages suivants (généralement inclus dans les distributions complètes) :
  - `babel` (français)
  - `tikz` et `pgfplots`
  - `listings`
  - `booktabs`
  - `hyperref`
  - `fancyhdr`
  - `amsmath`

## Compilation

### Méthode simple (pdflatex)

```bash
cd docs/latex
pdflatex main.tex
pdflatex main.tex  # Deuxième passage pour les références
```

### Méthode recommandée (latexmk)

```bash
cd docs/latex
latexmk -pdf main.tex
```

### Nettoyage des fichiers temporaires

```bash
latexmk -c  # Nettoie les fichiers auxiliaires
latexmk -C  # Nettoie tout, y compris le PDF
```

## Compilation en ligne

Si vous n'avez pas LaTeX installé localement, vous pouvez utiliser :

- [Overleaf](https://www.overleaf.com/) - Éditeur LaTeX en ligne
- [Papeeria](https://papeeria.com/) - Alternative gratuite

Pour utiliser Overleaf :
1. Créez un nouveau projet
2. Uploadez tous les fichiers `.tex`
3. Compilez avec le bouton "Recompile"

## Personnalisation

### Page de garde

Modifiez `sections/page_garde.tex` pour :
- Ajouter le logo de votre université
- Modifier le nom de l'encadrant
- Ajuster les dates

### Captures d'écran

Ajoutez vos captures d'écran dans le dossier `figures/` et référencez-les dans `sections/annexes.tex` :

```latex
\begin{figure}[h]
    \centering
    \includegraphics[width=0.8\textwidth]{figures/screenshot.png}
    \caption{Description de la capture}
    \label{fig:screenshot}
\end{figure}
```

## Contenu du rapport

| Chapitre | Pages estimées | Contenu |
|----------|----------------|---------|
| Introduction | 3-4 | Contexte, problématique, objectifs |
| État de l'art | 5-6 | Green IT, modèles de calcul, outils existants |
| Situation initiale | 4-5 | Besoins, contraintes, architecture cible |
| Actions réalisées | 10-12 | Implémentation détaillée avec code |
| Situation finale | 5-6 | Résultats, analyse, limitations |
| Conclusion | 2-3 | Bilan, perspectives |
| Annexes | 8-10 | Diagrammes, API, configuration |
| Glossaire | 2 | Définitions |
| Bibliographie | 2 | Sources |

**Total estimé : 40-50 pages**

## Support

Pour toute question sur la compilation ou le contenu, consultez :
- La documentation LaTeX : https://www.latex-project.org/help/documentation/
- Le wiki LaTeX : https://en.wikibooks.org/wiki/LaTeX
