using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupClient.Model
{
    public class UploadResult
    {
        public List<string> SuccessFiles { get; } = new List<string>();
        public List<FailedFile> FailedFiles { get; } = new List<FailedFile>();
        public List<SkippedFile> SkippedFiles { get; } = new List<SkippedFile>();
    }
}
