using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading; // Add this for cancellation support

namespace BackUpFolderApp
{
    class BackUpProcessor
    {
        string InputFolder { get; set; }
        string ReplicaFolder { get; set; }
        int BackUpInterval { get; set; }
        string LogFilePath { get; set; }
        DateTime? LastRun { get; set; }

        readonly FileManager _fileManager;
        readonly Logger _logger;

        public BackUpProcessor(string inputFolder, string replicaFolder, int backUpInterval, string logFilePath)
        {
            InputFolder = inputFolder;
            ReplicaFolder = replicaFolder;
            BackUpInterval = backUpInterval;
            LogFilePath = logFilePath;
            LastRun = null;
            _fileManager = new FileManager();
            _logger = new Logger(LogFilePath);
        }

        public void StartBackUp()
        {
            _logger.Log($"Starting backup from {InputFolder} to {ReplicaFolder} in interval of {BackUpInterval} seconds...");

            if (LastRun != null)
            {
                LastRun = DateTime.UtcNow;
            }

            _logger.Log("Cleaning replica folder...");
            CleanReplicaSubFolder(ReplicaFolder);

            _logger.Log("Syncing folders...");
            CopyingFolders(InputFolder);

            _logger.Log($"Backup completed at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");

            LastRun = DateTime.UtcNow;
        }

        public void CleanReplicaSubFolder(string replicaSubFolder)
        {
            List<string> replicaFolders = _fileManager.GetListOfFolders(replicaSubFolder);
            foreach (string subFolder in replicaFolders)
            {
                string relativePathToReplicaSubFolder = _fileManager.GetRelativePath(ReplicaFolder, subFolder);
                string correspondingInputSubFolder = _fileManager.CombinePaths(InputFolder, relativePathToReplicaSubFolder);
                if (!_fileManager.PathExists(correspondingInputSubFolder))
                {
                    _fileManager.DeleteFolder(subFolder);
                    _logger.Log($"Deleted folder: {subFolder}");
                }
                else
                {
                    CleanReplicaSubFolder(subFolder); // recursion
                }
            }

            List<string> files = _fileManager.GetListOfFiles(replicaSubFolder);
            foreach (string file in files)
            {
                string relativePathToReplicaFile = _fileManager.GetRelativePath(ReplicaFolder, file);
                string correspondingInputFile = _fileManager.CombinePaths(InputFolder, relativePathToReplicaFile);
                if (!_fileManager.PathExists(correspondingInputFile))
                {
                    _fileManager.DeleteFile(file);
                    _logger.Log($"Deleted file: {file}");
                }
            }
        }

        public void CopyingFolders(string inputSubFolder)
        {
            List<string> inputSubFolders = _fileManager.GetListOfFolders(inputSubFolder);
            foreach (string subFolder in inputSubFolders) {
                string relativePathToInputSubFolder = _fileManager.GetRelativePath(InputFolder, subFolder);
                string correspondingReplicaSubFolder = _fileManager.CombinePaths(ReplicaFolder, relativePathToInputSubFolder);
                if (!_fileManager.PathExists(correspondingReplicaSubFolder))
                {
                    _fileManager.CopyInputSubFolderToReplica(subFolder, correspondingReplicaSubFolder);
                    _logger.Log($"Replicated folder: {correspondingReplicaSubFolder}");
                }
                else { 
                    CopyingFolders(subFolder); // recursion
                }
            }
            foreach (string inputFile in _fileManager.GetListOfFiles(inputSubFolder))
            {
                string relativePathToInputFile = _fileManager.GetRelativePath(InputFolder, inputFile);
                string correspondingReplicaFile = _fileManager.CombinePaths(ReplicaFolder, relativePathToInputFile);
                BackupFile backupFile = _fileManager.GetBackupFileFromPath(inputFile, InputFolder);
                if (backupFile == null)
                {
                    _logger.Log($"Skipping invalid file: {inputFile}");
                    continue;
                }
                BackupFile replicaFile = _fileManager.GetBackupFileFromPath(correspondingReplicaFile, ReplicaFolder);
                if (replicaFile == null) { 
                    _logger.Log($"File: {backupFile.RelativePath} doesn't exist in replica folder, copying from input folder.");
                    replicaFile = new BackupFile(backupFile.RelativePath, DateTime.UtcNow, 0, correspondingReplicaFile, null);
                    _fileManager.CopyInputFileToReplica(backupFile, replicaFile);
                }
                else if (!backupFile.IsSameAsReplica(replicaFile, LastRun))
                {
                    _logger.Log($"File: {backupFile.RelativePath} is different in replica folder, copying from input folder.");
                    _fileManager.CopyInputFileToReplica(backupFile, replicaFile);
                    _logger.Log($"Copied file: {correspondingReplicaFile}");
                }
                else
                {
                    // files are the same, do nothing
                }
            }
        }
    }
}
