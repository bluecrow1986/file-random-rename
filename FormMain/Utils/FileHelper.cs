using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormMain
{
    public class FileHelper
    {
        /// <summary>
        /// 重命名文件（保留原路径，仅修改文件名）
        /// </summary>
        /// <param name="originalFilePath">原文件的完整路径</param>
        /// <param name="newFileName">新的文件名（含扩展名）</param>
        /// <returns>是否成功重命名</returns>
        public static bool RenameFile(string originalFilePath, string newFileName)
        {
            try
            {
                // 验证原文件是否存在
                if (!File.Exists(originalFilePath))
                {
                    throw new Exception($"错误：文件不存在 - {originalFilePath}");
                }

                // 获取原文件所在目录
                string directory = Path.GetDirectoryName(originalFilePath);

                // 构建新文件完整路径
                string newFilePath = Path.Combine(directory, newFileName);

                // 检查新文件名是否已存在
                if (File.Exists(newFilePath))
                {
                    throw new Exception($"错误：目标文件已存在 - {newFilePath}");
                }

                // 执行重命名操作
                File.Move(originalFilePath, newFilePath);
                Console.WriteLine($"文件重命名成功：\n{originalFilePath} -> \n{newFilePath}");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"重命名失败：{ex.Message}");
            }
        }
    }
}
