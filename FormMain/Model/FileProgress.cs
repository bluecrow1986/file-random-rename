using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupClient.Model
{
    public class FileProgress
    {
        public string FileName { get; set; }
        public long TotalSize { get; set; }
        public long ProcessedSize { get; set; }
    }
}
