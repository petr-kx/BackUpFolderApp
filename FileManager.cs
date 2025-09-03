using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackUpFolderApp
{
    class FileManager
    {
        public bool IsValidFilePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("The path is null or empty.");
                return false;
            }
            if (path.IndexOfAny(System.IO.Path.GetInvalidPathChars()) != -1)
            {
                Console.WriteLine("The path contains invalid characters.");
                return false;
            }
            
            return true;
        }

        public bool PathExists(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            FileAttributes attr;
            try             {
                // get the file attributes for file or directory
                attr = File.GetAttributes(path);
            }
            catch (System.IO.FileNotFoundException)
            {
                return false;
            }
            catch (System.IO.DirectoryNotFoundException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("You do not have permission to access this path.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while accessing the path: {ex.Message}");
                return false;
            }

            // get the file attributes for file or directory
            attr = File.GetAttributes(path);

            if (attr.HasFlag(FileAttributes.Directory))
            { 
                return Directory.Exists(path); 
            }
            else 
            {
                return File.Exists(path);
            }
        }

        public bool IsFolder(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }
            // get the file attributes for file or directory
            FileAttributes attr = File.GetAttributes(path);
            return attr.HasFlag(FileAttributes.Directory);
        }

        public List<string> GetListOfFolders(string pathToFolder)
        {
            if (string.IsNullOrWhiteSpace(pathToFolder) || !PathExists(pathToFolder) || !IsFolder(pathToFolder))
            {
                return new List<string>();
            }
            try
            {
                return Directory.GetDirectories(pathToFolder).ToList();
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("You do not have permission to access this path.");
                return new List<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while accessing the path: {ex.Message}");
                return new List<string>();
            }
        }

        public List<string> GetListOfFiles(string pathToFolder)
        {
            if (string.IsNullOrWhiteSpace(pathToFolder) || !PathExists(pathToFolder) || !IsFolder(pathToFolder))
            {
                return new List<string>();
            }
            try
            {
                return Directory.GetFiles(pathToFolder).ToList();
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("You do not have permission to access this path.");
                return new List<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while accessing the path: {ex.Message}");
                return new List<string>();
            }
        }

        public void DeleteFolder(string pathToFolder)
        {
            if (string.IsNullOrWhiteSpace(pathToFolder) || !PathExists(pathToFolder) || !IsFolder(pathToFolder))
            {
                return;
            }
            try
            {
                Directory.Delete(pathToFolder, true);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("You do not have permission to delete this folder.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting the folder: {ex.Message}");
            }
        }

        public void DeleteFile(string pathToFile)
        {
            if (string.IsNullOrWhiteSpace(pathToFile) || !PathExists(pathToFile) || IsFolder(pathToFile))
            {
                return;
            }
            try
            {
                File.Delete(pathToFile);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("You do not have permission to delete this file.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting the file: {ex.Message}");
            }
        }

        public string CalculateMd5Checksum(string absolutePath)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                using (var stream = System.IO.File.OpenRead(absolutePath))
                {
                    var hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }
        }

        public string GetRelativePath(string parentFolder, string path)
        {
            return path.Substring(parentFolder.Length).TrimStart(System.IO.Path.DirectorySeparatorChar);
        }

        public string CombinePaths(string parentFolder, string path)
        {
            return System.IO.Path.Combine(parentFolder, path);
        }

        public void CopyInputSubFolderToReplica(string subFolder, string replicaFolder)
        {
            if (!PathExists(subFolder) || !IsFolder(subFolder))
            {
                return;
            }
            CopyDirectory(subFolder, replicaFolder);
        }

        public void CopyInputFileToReplica(BackupFile inputFile, BackupFile correspondingReplicaFile)
        {
            if (!PathExists(inputFile.AbsolutePath))
            {
                return;
            }
            CopyFile(inputFile.AbsolutePath, correspondingReplicaFile.AbsolutePath);
        }

        public BackupFile GetBackupFileFromPath(string path, string parentFolder)
        {
            if (string.IsNullOrWhiteSpace(path) || !PathExists(path))
            {
                return null;
            }

            if (IsFolder(path))
            {
                Console.WriteLine($"The {path} is a folder, not file.");
                return null;
            }

            FileInfo fileInfo = new System.IO.FileInfo(path);
            string relativePath = GetRelativePath(parentFolder, path);
            DateTime? created = null;
            try
            {
                created = fileInfo.CreationTimeUtc;
            }
            catch (Exception)
            {
                // Some file systems do not support creation time
            }
            return new BackupFile(relativePath, fileInfo.LastWriteTimeUtc, fileInfo.Length, path, created);
        }

        private void CopyDirectory(string sourceDir, string destinationDir)
        {
            // Get information about the source directory
            var dir = new DirectoryInfo(sourceDir);

            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();

            // Create the destination directory
            Directory.CreateDirectory(destinationDir);

            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath);
            }

            foreach (DirectoryInfo subDir in dirs)
            {
                string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                CopyDirectory(subDir.FullName, newDestinationDir);
            }
        }

        private void CopyFile(string sourceFile, string destinationFile)
        {
            File.Copy(sourceFile, destinationFile, true);
        }

    }
}
