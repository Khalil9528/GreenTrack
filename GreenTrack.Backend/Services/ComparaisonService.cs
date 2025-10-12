using LibGit2Sharp;
using System.Linq;

namespace GreenTrack.Backend.Services
{
    /// <summary>
    /// Service de comparaison entre deux versions d’un dépôt Git.
    /// Permet de déterminer si un nouveau build ou une exécution de pipeline est nécessaire
    /// en détectant des changements significatifs entre deux commits.
    /// </summary>
    public class ComparaisonService
    {
        /// <summary>
        /// Vérifie si une reconstruction (build) est nécessaire
        /// en comparant les dernières versions d’un ancien dépôt et d’un nouveau dépôt cloné.
        /// </summary>
        /// <param name="newRepoPath">Chemin absolu du nouveau dépôt cloné depuis Git.</param>
        /// <param name="oldRepoPath">Chemin absolu de l’ancien dépôt précédemment stocké.</param>
        /// <returns>
        /// <c>true</c> si des changements significatifs ont été détectés (build nécessaire),
        /// <c>false</c> sinon (aucune modification utile).
        /// </returns>
        /// <remarks>
        /// Les fichiers à faible impact (ex : .md, .txt, .json) sont ignorés lors de la comparaison.
        /// Si aucun dépôt précédent n’existe, la méthode retourne <c>true</c> automatiquement.
        /// </remarks>
        public bool EstBuildNecessaire(string newRepoPath, string oldRepoPath)
        {
            // 🧱 Aucun dépôt précédent : build obligatoire
            if (!Directory.Exists(oldRepoPath))
                return true;

            // 🧩 Ouverture des deux dépôts avec LibGit2Sharp
            using (var newRepo = new Repository(newRepoPath))
            using (var oldRepo = new Repository(oldRepoPath))
            {
                var lastCommitNew = newRepo.Head.Tip;
                var lastCommitOld = oldRepo.Head.Tip;

                // 🧮 Comparaison des arbres Git entre les deux derniers commits
                var changes = newRepo.Diff.Compare<TreeChanges>(
                    lastCommitOld.Tree, lastCommitNew.Tree
                );

                // 🔍 Filtrage des fichiers non pertinents
                var changementsSignificatifs = changes
                    .Where(c =>
                        !c.Path.EndsWith(".md") &&
                        !c.Path.EndsWith(".txt") &&
                        !c.Path.EndsWith(".json"))
                    .ToList();

                // ✅ Retourne true si des changements nécessitent un build
                return changementsSignificatifs.Any();
            }
        }
    }
}
