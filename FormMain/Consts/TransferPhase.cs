using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupClient.Consts
{
    public enum TransferPhase
    {
        Connecting,
        CreatingDirectory,
        Uploading,
        Verifying,
        Completed,
        Failed
    }
}
