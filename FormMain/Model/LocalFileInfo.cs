using BackupClient.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupClient.Model
{
    public class LocalFileInfo
    {
        public string Name
        {
            get;
            set;
        }

        public FileTypeEnum FileType
        {
            get;
            set;
        }

        public string Path
        {
            get;
            set;
        }

        public string RootPath
        {
            get;
            set;
        }
    }
}
