using BackUpFolderApp;
using System.IO;

class Program
{
    private static void Main(string[] args)
    {
        var fileManager = new FileManager();

        Console.WriteLine("Welcome to the BackUp Folder App! Please type in input values. For exit press Ctrl+C");

        Console.WriteLine("Enter the full path to the input folder name:");
        string inputFolder = InputFolderPath(fileManager);
        // testing
        //string inputFolder = @"C:\dev\tmp\input";
        //Console.WriteLine($"Input folder set to: {inputFolder}");


        // todo check for system files and folders and throw error if any found
        Console.WriteLine("Enter the replica folder path:");
        string replicaFolder = InputReplicaFolderPath(fileManager, inputFolder);
        // testing
        //string replicaFolder = @"C:\dev\tmp\replica";
        //Console.WriteLine($"Replica folder set to: {replicaFolder}");

        Console.WriteLine("Enter the log file path:");
        string logFilePath = InputLogFilePath(fileManager, replicaFolder);
        // testing  
        //string logFilePath = @"C:\dev\tmp\log.txt";
        //Console.WriteLine($"Log file path set to: {logFilePath}");

        Console.WriteLine("Enter the sync interval in seconds:");
        int syncInterval = InputSyncInterval();
        // testing  
        //int syncInterval = 10;
        //Console.WriteLine($"Sync interval set to: {syncInterval} seconds");

        var backupProcessor = new BackUpProcessor(inputFolder, replicaFolder, syncInterval, logFilePath);

        // Run backup periodically
        while (true)
        {
            backupProcessor.StartBackUp();
            Thread.Sleep(syncInterval * 1000);
        }
    }

    static string InputPath(FileManager fileManager)
    {
        string path;
        do
        {
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("The path is null or empty.");
                continue;
            }

            if (!fileManager.IsValidFilePath(input))
            {
                Console.WriteLine("The path contains invalid characters. Please enter a valid path:");
                continue;
            }

            path = input;
            break;

        } while (true);

        return path;
    }
    
    static string InputFolderPath(FileManager fileManager)
    {
        string path;

        do
        {
            path = InputPath(fileManager);
            if (!fileManager.PathExists(path))
            {
                Console.WriteLine("The path does not exist. Please enter an existing path:");
                continue;
            }

            if (!fileManager.IsFolder(path))
            {
                Console.WriteLine("The path is not a folder. Please enter a folder path:");
                continue;
            }

            break;

        } while (true);


        return path;
    }

    static int InputSyncInterval()
    {
        int syncInterval;
        do
        {
            string? intervalInput = Console.ReadLine();
            if (!int.TryParse(intervalInput, out syncInterval) || syncInterval <= 0)
            {
                Console.WriteLine("Invalid sync interval entered. Please enter a positive integer:");
                continue;
            }
            break;
        } while (true);
        return syncInterval;
    }

    static string InputReplicaFolderPath(FileManager fileManager, string inputFolder)
    {
        string path;
        do
        {
            path = InputFolderPath(fileManager);
            
            if (Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar).Equals(Path.GetFullPath(inputFolder).TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The replica folder cannot be the same as the input folder. Please enter a different folder path:");
                continue;
            }
            
            if (Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar).StartsWith(Path.GetFullPath(inputFolder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The replica folder cannot be a subfolder of the input folder. Please enter a different folder path:");
                continue;
            }

            break;
        } while (true);
        return path;
    }

    static string InputLogFilePath(FileManager fileManager, string replicaFolder)
    {
        string path;
        do
        {
            path = InputPath(fileManager);
            string directory = Path.GetDirectoryName(path) ?? string.Empty;
            if (!fileManager.PathExists(directory))
            {
                Console.WriteLine("The directory for the log file does not exist. Please enter a valid log file path:");
                continue;
            }
            if (Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar).StartsWith(Path.GetFullPath(replicaFolder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The log file cannot be inside the replica folder. Please enter a different log file path:");
                continue;
            }

            break;
        } while (true);
        return path;
    }
}