using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace 找零錢
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////HW1:如何以最少的硬幣數量的組合就能夠兌換完畢
            ////貪婪演算法(只能解不可重複使用硬幣情況)
            //int money = 14;
            //int[] coins = { 10, 7, 2, 1 };    // 硬幣種類
            //int count = 0;
            //foreach (int coin in coins)
            //{
            //    count += money / coin;
            //    money %= coin;
            //}
            //Console.WriteLine(count);

            //DP 解法(可重複使用硬幣) 
            // 加碼: 同時需印出是哪些硬幣的組合
            int money = 14;
            int[] coins = { 10, 7, 2, 1 };    // 硬幣種類
            (int result, List<int> coinUse) = FindMinCoins(money, coins);
            Console.WriteLine(result + ":" + string.Join(",", coinUse));




            //Hw2:請列出ABC的所有不重複組合
            //ABC ACB BAC BCA CAB CBA
            //String input = "ABC";
            //List<string> results = GetResult(input);
            //foreach (var item in results)
            //{
            //    Console.WriteLine(item);
            //}


            //// Practice(找連續子陣列)
            ////給定一個數字陣列，找出陣列中任何連續子陣列的最大和。 
            ////舉例來說，給定陣列[34, -50, 42, 14, -5, 86]，最大和為 137，因為我們會取元素 42、14、-5 和 86。 
            ////給定陣列[-5, -1, -8, -9]，最大和為 0，因為我們不會取任何元素。 請在 O(N) 時間內完成。 
            //int[] arr = { 34, -50, 42, 14, -5, 86 };
            //int result = MaxSubArray(arr);
            //Console.WriteLine(result);
        }
        static int MaxSubArray(int[] nums)
        {
            int best = 0;
            int temp = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                temp += nums[i];
                if (temp < 0)
                    temp = 0;
                if (best < temp)
                    best = temp;
            }
            return best;
        }
        static (int, List<int>) FindMinCoins(int amount, int[] coins)
        {
            int[] coinUse = new int[amount + 1]; // 紀錄「當金額 = i，達到最少硬幣數時，最後使用的是哪一枚硬幣」
            int[] dp = new int[amount + 1];
            dp[0] = 0; // 初始值：0 元需要 0 個硬幣
            for (int i = 1; i <= amount; i++) // 遍歷除了0以外的所有的dp[]陣列
            {
                dp[i] = int.MaxValue;
                for (int j = 0; j < coins.Length; j++) // 遍歷所有的coins選項
                {
                    if (i - coins[j] >= 0 && dp[i - coins[j]] != int.MaxValue)
                    {
                        if (dp[i - coins[j]] + 1 < dp[i]) // if 要更新最少硬幣數
                        {
                            // dp[3] = dp[3-coin] +1
                            dp[i] = Math.Min(dp[i], dp[i - coins[j]] + 1);
                            coinUse[i] = coins[j]; // 記錄最後使用的是哪一枚硬幣，之後要回朔（backtracking）

                        }

                    }
                }
            }
            List<int> result = new List<int>();
            int current = amount; // 目標總金額
            if (dp[amount] != int.MaxValue)
            {
                while (current > 0)
                {
                    result.Add(coinUse[current]);
                    current -= coinUse[current]; // 一路把最後使用的那一枚硬幣減到總金額歸0為止
                }
                return (dp[amount], result);
            }

            return (-1, result);
        }


        static List<string> GetResult(string s)
        {
            List<string> list = new List<string>();

            for (int i = 0; i < s.Length; i++)
            {
                for (int j = 0; j < s.Length; j++)
                {
                    if (j == i)
                        continue;

                    for (int k = 0; k < s.Length; k++)
                    {
                        if (k == i || k == j)
                            continue;


                        for (int l = 0; l < s.Length; l++)
                        {
                            if (k == i || k == j || k == l)
                                continue;

                            list.Add($"{s[i]}{s[j]}{s[k]}{s[l]}");
                        }
                    }
                }
            }
            return list;
        }


    }
}

