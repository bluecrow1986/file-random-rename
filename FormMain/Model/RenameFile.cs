using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormMain.Model
{
    public class RenameFile
    {
        public RenameFile(string path, string name)
        {
            this.Path = path;
            this.Name = name;
        }

        /// <summary>
        /// 文件绝对路径
        /// </summary>
        public string Path
        {
            get;
            set;
        }

        /// <summary>
        /// 新文件名
        /// </summary>
        public string Name
        {
            get;
            set;
        }
    }
}
