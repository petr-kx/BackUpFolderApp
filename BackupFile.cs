using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackUpFolderApp
{
    class BackupFile
    {
        public string AbsolutePath { get; set; }
        public string RelativePath { get; set; }
        public DateTime LastModified { get; set; }
        public DateTime? Created { get; set; } // Nullable for filesystems that don't support creation time
        public long Size { get; set; }

        FileManager fileManager = new FileManager();

        public BackupFile(string relativePath, DateTime lastModified, long size, string absolutePath, DateTime? created)
        {
            RelativePath = relativePath;
            LastModified = lastModified;
            Size = size;
            AbsolutePath = absolutePath;
            Created = created;
        }

        public bool IsSameAsReplica(BackupFile replica, DateTime? lastBackupRun)
        {
            if (replica == null)
            { 
                return false; 
            }

            if (RelativePath == replica.RelativePath && Size == replica.Size)
            {
                // if last backup run is unknown we need to use Md5 checksum comparison
                // if replica file has not created time we need to use Md5 checksum comparison
                // if replica file was created after last backup run we need to use Md5 checksum comparison
                // if replica file was modified after creation we need to use Md5 checksum comparison
                // if replica file was modified after last backup run we need to use Md5 checksum comparison
                if (!lastBackupRun.HasValue || !replica.Created.HasValue || replica.Created.Value > lastBackupRun.Value || replica.LastModified > replica.Created.Value || replica.LastModified > lastBackupRun.Value)
                {
                    string thisChecksum = fileManager.CalculateMd5Checksum(AbsolutePath);
                    string otherChecksum = fileManager.CalculateMd5Checksum(replica.AbsolutePath);
                    return thisChecksum == otherChecksum;
                }
                else
                {
                    return true;
                }
            }

            // path or size are different
            return false;
        }
    }
}
