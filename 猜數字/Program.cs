using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace 猜數字
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //猜數字:遊戲開始時電腦會隨機生成n個不重複的數字，玩家會猜電腦的數字。
            //若數字正確但位置不正確則回傳B
            //若數字正確且位置正確則回傳A
            //滿足nA則遊戲結束否則持續進行
            Console.Write("請輸入要玩幾位數的猜數字遊戲: ");
            int count = int.Parse(Console.ReadLine());
            int[] answer = GenerateRandomNumbers(count);
            while (true)
            {
                int[] guess = GenerateNonRepeatNumbers(count);
                (int, int) numAnumB = GetResult(answer, guess);

                // 若玩家猜錯
                if (numAnumB.Item1 != count)
                {
                    Console.WriteLine($"{numAnumB.Item1}A{numAnumB.Item2}B，再試一次!");
                    continue;
                }
                // 若玩家猜對了
                break;
            }
            Console.WriteLine("Bingo!!!");
        }

        // 1. 產生隨機的 n 個不重複數字當作題目
        // 2. 玩家會輸入 n 個數字，如果 "有重複的數字 or 長度超過 n 個" 就要再輸入一次
        // 3. 題目跟猜測的數字做比對
        // 4. 如果位置一樣，數字也一樣就 A ; 如果位置不一樣但數字一樣就 B
        // 5. 回傳目前是幾 A 幾 B
        // 6. 持續到 nA 就結束

        static int[] GenerateRandomNumbers(int count = 4)
        {
            // 這個寫法是洗牌法(特殊演算法)
            int[] nums = new int[10];
            for (int i = 0; i < 10; i++)
                nums[i] = i;
            Random random = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 9; i > 0; i--)
            {
                int j = random.Next(0, i + 1);

                (nums[i], nums[j]) = (nums[j], nums[i]); // 此寫法叫做SWAP方法

            }
            int[] answer = nums.Take(count).ToArray();
            return answer;



            // 這是另一種寫法(想不到洗牌法的話可以這樣寫)
            //Random random = new Random(Guid.NewGuid().GetHashCode());
            //int[] nums = new int[count];
            //for (int i = 0; i < count; i++)
            //{
            //    nums[i] = random.Next(0, 10);
            //    for (int j = 0; j < i; j++)
            //    {
            //        if (nums[j] == nums[i])
            //        {
            //            nums[i] = random.Next(0, 10);
            //            j = -1; // that's the point!!!
            //        }
            //    }
            //}
            //return nums;
        }
        static int[] GenerateNonRepeatNumbers(int count)
        {
            while (true)
            {
                Console.Write($"輸入 {count} 位數不重複的數字: ");
                string input = Console.ReadLine();

                // check 長度
                if (input.Length != count)
                {
                    Console.WriteLine($"輸入長度錯誤，長度為{count}");
                    continue;
                }
                if (HasDuplicate(input))
                    continue;

                // 通過檢驗
                int[] guess = new int[count];
                for (int i = 0; i < count; i++)
                {
                    guess[i] = input[i] - '0'; // 把一個字串中數字拆成每個字元來看，所以要 - '0'才會可以轉回int整數的樣子
                }
                return guess;
            }

        }
        static bool HasDuplicate(string input)
        {
            for (int i = 0; i < input.Length; i++)
            {
                for (int j = i + 1; j < input.Length; j++)
                {
                    if (input[i] == input[j])
                    {
                        Console.WriteLine("請勿輸入含有重複的數字");
                        return true;
                    }
                }
            }
            return false;
        }



        static (int, int) GetResult(int[] answer, int[] userinput)
        {
            int A = 0, B = 0;
            for (int i = 0; i < answer.Length; i++)
            {
                for (int j = 0; j < answer.Length; j++)
                {
                    if (userinput[i] == answer[j])
                    {
                        if (i == j)
                            A++;
                        else
                            B++;
                        break;
                    }
                }

            }
            return (A, B);
        }
    }
}
