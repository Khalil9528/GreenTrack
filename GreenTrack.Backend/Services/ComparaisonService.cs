using LibGit2Sharp;
using System.Linq;

namespace GreenTrack.Backend.Services
{
    public class ComparaisonService
    {
        public bool EstBuildNecessaire(string newRepoPath, string oldRepoPath)
        {
            if (!Directory.Exists(oldRepoPath))
                return true; // aucun repo précédent, donc build obligatoire

            using (var newRepo = new Repository(newRepoPath))
            using (var oldRepo = new Repository(oldRepoPath))
            {
                var lastCommitNew = newRepo.Head.Tip;
                var lastCommitOld = oldRepo.Head.Tip;

                // Comparer les deux commits
                var changes = newRepo.Diff.Compare<TreeChanges>(
                    lastCommitOld.Tree, lastCommitNew.Tree
                );

                // Ignorer les changements non significatifs
                var changementsSignificatifs = changes
                    .Where(c =>
                        !c.Path.EndsWith(".md") &&
                        !c.Path.EndsWith(".txt") &&
                        !c.Path.EndsWith(".json"))
                    .ToList();

                return changementsSignificatifs.Any();
            }
        }
    }
}
