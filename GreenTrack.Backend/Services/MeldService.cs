using System.Diagnostics;

namespace GreenTrack.Backend.Services
{
    public class MeldService
    {
        public void CompareFolders(string path1, string path2)
        {
            try
            {
                if (!Directory.Exists(path1) || !Directory.Exists(path2))
                {
                    Console.WriteLine("⚠️ Un ou plusieurs dossiers à comparer n’existent pas.");
                    return;
                }

                Console.WriteLine($"🔍 Ouverture de Meld pour comparaison :\n  1️⃣ {path1}\n  2️⃣ {path2}");

                var psi = new ProcessStartInfo
                {
                    FileName = @"C:\Program Files\Meld",
                    Arguments = $"\"{path1}\" \"{path2}\"",
                    UseShellExecute = true,
                    CreateNoWindow = false
                };

                Process.Start(psi);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Impossible d’ouvrir Meld automatiquement : {ex.Message}");
            }
        }
    }
}
