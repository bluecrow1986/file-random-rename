using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormMain
{
    public class StringHelper
    {
        public static string[] GenerateArray(int length, int zeroPaddingLength)
        {
            // 创建初始数组并填充补零后的数字字符串
            string[] result = new string[length];
            for (int i = 0; i < length; i++)
            {
                // 数字加1后补零格式化
                result[i] = (i + 1).ToString().PadLeft(zeroPaddingLength, '0');
            }

            // 使用Fisher-Yates洗牌算法随机打乱数组
            Random rng = new Random();
            for (int i = length - 1; i > 0; i--)
            {
                int swapIndex = rng.Next(i + 1);
                // 交换元素
                string temp = result[i];
                result[i] = result[swapIndex];
                result[swapIndex] = temp;
            }

            return result;
        }
    }
}
