using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackUpFolderApp
{
    class BackupFolder
    {
        string AbsolutePath { get; set; }
        string RelativePath { get; set; }

        public BackupFolder(string absolutePath, string relativePath)
        {
            AbsolutePath = absolutePath;
            RelativePath = relativePath;
        }
    }
}
