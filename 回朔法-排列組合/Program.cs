using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 回朔法_排列組合
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// list (串列)是連續記憶體，C#中處裡較快，link list (鏈結串列)是不連續記憶體，C#中處裡較慢較少用。
            //// 完成ABC可重複排列
            //String input = "ABC";
            //List<string> results = new List<string>(); // 存放最終結果
            //List<string> result = new List<string>(); // 暫存每個節點的目前內容
            //Permutation(input, results, result);
            ////HW1: 完成ABC不重複排列
            //PermutationNonRepeat(input, results, result);
            //foreach (string s in results)
            //{
            //    Console.WriteLine(s);
            //}

            //HW2: 完成製成排序的不重複組合
            var steps = new List<Step>
            {
                new Step { StepOrder = 1, StageName = "MP3V5004GP_6L_14_FH1_01_ASE-KR" }, // a1
                new Step { StepOrder = 2, StageName = "MP3V5004GP_1A_14_FC2_01_ASE-KR" }, // 2.1 -> b1
                new Step { StepOrder = 2, StageName = "MP3V5004GP_1B_14_FC2_01_ASE-KR" }, // 2.2 -> b2
                new Step { StepOrder = 2, StageName = "MP3V5004GP_6L_14_FC2_01_ASE-KR" }, // 2.3 -> b3
                new Step { StepOrder = 3, StageName = "MP3V5005GA_1A_14_FC2_01_ASE-KR" }, // 3.1 -> c1
                new Step { StepOrder = 3, StageName = "MP3V5005GA_1B_14_FC2_01_ASE-KZ" }, // 3.2 -> c2
                new Step { StepOrder = 3, StageName = "MP3V5005GA_6L_14_FC2_01_ASE-KC" }  // 3.3 -> c3
            };



            // ORM => Object Relaction Mapping
            //var stepGroups = steps.GroupBy(x => x.StepOrder)
            //    .OrderBy(x => x.Key)
            //    .Select(x => x.Select(y => y.StageName).ToList())
            //    .ToList();

            //var results = new List<string>();
            //var result = new List<string>();
            //GetCombination(stepGroups, 0, results, result);

            ////等同上面的 ORM 寫法(上面是用sql寫，這邊是用C#寫)
            Dictionary<int, List<string>> dict = new Dictionary<int, List<string>>();
            foreach (var item in steps)
            {
                // 如果字典「已經有這個 StepOrder」
                if (dict.ContainsKey(item.StepOrder))
                {
                    dict[item.StepOrder].Add(item.StageName);
                    continue;
                }
                // 如果字典「還沒有這個 StepOrder」
                dict[item.StepOrder] = new List<string>() { item.StageName };
            }

            //1
            //  -a1
            //2
            //  -b1
            //  -b2
            //  -b3
            //3
            //  -c1
            //  -c2
            //  -c3


            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_1A_14_FC2_01_ASE-KR, MP3V5005GA_1A_14_FC2_01_ASE-KR // 1 2.1 3.1 -> a, b1, c1
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_1A_14_FC2_01_ASE-KR, MP3V5005GA_1B_14_FC2_01_ASE-KZ // 1 2.1 3.2 -> a, b1, c2
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_1A_14_FC2_01_ASE-KR, MP3V5005GA_6L_14_FC2_01_ASE-KC // 1 2.1 3.3 -> a, b1, c3
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_1B_14_FC2_01_ASE-KR, MP3V5005GA_1A_14_FC2_01_ASE-KR // 1 2.2 3.1 -> a, b2, c1
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_1B_14_FC2_01_ASE-KR, MP3V5005GA_1B_14_FC2_01_ASE-KZ // 1 2.2 3.2 -> a, b2, c2
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_1B_14_FC2_01_ASE-KR, MP3V5005GA_6L_14_FC2_01_ASE-KC // 1 2.2 3.3 -> a, b2, c3
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_6L_14_FC2_01_ASE-KR, MP3V5005GA_1A_14_FC2_01_ASE-KR // 1 2.3 3.1 -> a, b3, c1
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_6L_14_FC2_01_ASE-KR, MP3V5005GA_1B_14_FC2_01_ASE-KZ // 1 2.3 3.2 -> a, b3, c2
            //MP3V5004GP_6L_14_FH1_01_ASE-KR, MP3V5004GP_6L_14_FC2_01_ASE-KR, MP3V5005GA_6L_14_FC2_01_ASE-KC // 1 2.3 3.3 -> a, b3, c3

            Console.ReadKey();
        }
        static void GetCombination(List<List<string>> groups, int stepindex, List<string> results, List<string> current)
        {
            if (current.Count == groups.Count)
            {
                results.Add(string.Join(",", current));
                return;
            }
            var group = groups[stepindex];
            for (int i = 0; i < group.Count; i++)
            {
                current.Add(group[i]);
                GetCombination(groups, stepindex + 1, results, current);
                current.RemoveAt(current.Count - 1);
            }
        }










        // ABC可重複排列
        static void Permutation(string s, List<string> results, List<string> result)
        {
            if (result.Count == s.Length) // 若result list暫存區已集滿3個數字(或已抵達第三層)
            {
                results.Add(string.Join("", result));
                return;
            }
            for (int i = 0; i < s.Length; i++) // i要去遍歷3層不同深度來做add, 遞迴, remove 
            {
                result.Add(s[i].ToString());
                Permutation(s, results, result);
                result.RemoveAt(result.Count - 1);
            }
        }
        // HW1: ABC不重複排列
        static void PermutationNonRepeat(string s, List<string> results, List<string> result)
        {
            if (result.Count == s.Length)
            {
                results.Add(string.Join("", result));
                return;
            }
            for (int i = 0; i < s.Length; i++)
            {
                // 紀錄(每層重計)已經有加到result list裡面的英文字母，若已經加到result list裡面了，就要跳過不進入for loop
                if (!result.Contains(s[i].ToString()))
                {
                    result.Add(s[i].ToString());
                    PermutationNonRepeat(s, results, result);
                    result.RemoveAt(result.Count - 1);
                }
            }
        }
    }
}
