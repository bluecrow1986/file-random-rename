using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupClient.Model
{
    public class FailedFile
    {
        public string FileName { get; }
        public string ErrorMessage { get; }

        public FailedFile(string fileName, string errorMessage)
        {
            FileName = fileName;
            ErrorMessage = errorMessage;
        }
    }
}
