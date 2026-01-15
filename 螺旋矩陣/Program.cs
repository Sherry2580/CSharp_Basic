using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 螺旋矩陣
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //給定一個 N x M 的數字矩陣，以順時針螺旋方式印出矩陣。
            //舉例來說，給定以下矩陣：

            // [[1, 2, 3, 4, 5],
            // [6, 7, 8, 9, 10],
            // [11, 12, 13, 14, 15],
            // [16, 17, 18, 19, 20]]

            //你應該印出以下內容：
            //1,2,3,4,5,10,15,20,19,18,17,16,11,6,7,8,9,14,13,12

            // 上下左右，縮減邊界
            int[,] matrix =
            {
                { 1, 2, 3, 4, 5 },
                { 6, 7, 8, 9, 10 },
                { 11, 12, 13, 14, 15 },
                { 16, 17, 18, 19, 20 }
            };

            List<int> result = CircleMatrix(matrix);
            Console.WriteLine(string.Join(",", result));
        }
        public static List<int> CircleMatrix(int[,] matrix)
        {
            int top = 0;
            int bottom = 3;
            int left = 0;
            int right = 4;
            List<int> result = new List<int>();

            while (left <= right && top <= bottom)
            {
                // 由左到右
                for (int column = left; column <= right; column++)
                {
                    result.Add(matrix[top, column]);
                }
                top++;
                // 由上到下
                for (int row = top; row <= bottom; row++)
                {
                    result.Add(matrix[row, right]);
                }
                right--;
                // 由右到左
                for (int column = right; column >= left; column--)
                {
                    result.Add(matrix[bottom, column]);
                }
                bottom--;
                // 由下到上
                for (int row = bottom; row >= top; row--)
                {
                    result.Add(matrix[row, left]);
                }
                left++;
            }
            return result;
        }
    }
}
