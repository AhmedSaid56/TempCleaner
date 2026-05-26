using System.IO;

namespace TempCleaner_Business.Services
{
    public class CleanerService
    {
        public static void Clean(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return;

            if (!Directory.Exists(path))
                return;

            try
            {
                IEnumerable<string> files =
                    Directory.EnumerateFiles(
                        path,
                        "*",
                        SearchOption.AllDirectories
                    );

                foreach (string file in files)
                {
                    TryDeleteFile(file);
                }
            }
            catch
            {
            }
        }

        private static void TryDeleteFile(string filePath)
        {
            try
            {
                File.SetAttributes(filePath, FileAttributes.Normal);

                File.Delete(filePath);
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (IOException)
            {
            }
            catch
            {
            }
        }
    }
}