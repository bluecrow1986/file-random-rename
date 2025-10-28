using BackupClient.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupClient.Model
{
    public class ProgressEventArgs : EventArgs
    {
        public string FilePath { get; set; }
        public long TotalSize { get; set; }
        public long ProcessedSize { get; set; }
        public int Progress { get; set; }
        public TransferPhase Phase { get; set; }
        public int TotalProgress => Progress; // 简化示例，实际应计算所有文件总进度
    }
}
