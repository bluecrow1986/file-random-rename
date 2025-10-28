using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupClient.Model
{
    public class SkippedFile
    {
        public string FileName { get; }
        public string Reason { get; }

        public SkippedFile(string fileName, string reason)
        {
            FileName = fileName;
            Reason = reason;
        }
    }
}
