using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 背包問題
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int max_weight = 8;
            int[] weights = { 4, 5, 2, 1, 6 };  // 每個水果的重量
            int[] price = { 4500, 5700, 2250, 1100, 6700 }; // 每個水果的價錢
            string[] names = { "李子", "蘋果", "橘子", "草莓", "甜瓜" };


            // dp 是一個二維陣列
            // 大小是[ max_weight + 1 ]
            int[] dp = new int[max_weight + 1];
            // 紀錄最終水果
            int[] name_index = new int[max_weight + 1];


            // dp[w]：在重量w下可以得到的最大price
            // dp[w] = Max(dp[w], dp[w - weights[i]] + price[i])
            for (int i = 0; i < price.Length; i++)
            {
                for (int w = max_weight; w >= weights[i]; w--)
                {
                    if (dp[w - weights[i]] + price[i] > dp[w])
                    {
                        dp[w] = Math.Max(dp[w], dp[w - weights[i]] + price[i]);
                        name_index[w] = i;
                    }
                }
            }
            List<string> result = new List<string>();
            int current = max_weight;
            while (current > 0)
            {
                int index = name_index[current];
                result.Add(names[index]);
                current -= weights[index];
            }
            Console.WriteLine(dp[max_weight] + ":" + string.Join(",", result));

        }
    }
}
