using CSharp基礎教學;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharp基礎教學
{
    //HW(9/4): 
    //2.完成貸款償還的判斷練習，其中金額的部分需要完成自動換算判斷(也就是80 or 800000) 都要可以通過
    //HW(9/11): 
    //1.將每一次的是或否的判斷都改為 可以允許接受 [y Y N n 是 否] 如果不是，就需要反覆輸入(當次輸入反覆而已)到直到可以為止
    //2.將每一次的使用者輸入都打包成函數
    //3.將下方的年收入的判斷條件，改為三元運算子

    internal class Money_Homework
    {
        /// <summary>
        /// 取得使用者問題的回答，返回 True/False 的結果
        /// </summary>
        /// <param name="question">指定提問的問題</param>
        /// <returns>若答案為正向，則回傳 True 反之為 False</returns>
        public bool GetUserAnswer(string question)
        {
            char[] answers = { 'y', 'Y', 'n', 'N', '是', '否' };
            while (true)
            {
                string answerString = string.Join("/", answers);
                Console.Write($"{question} ({answerString}):");
                char input = Console.ReadLine()[0];
                if (!answers.Contains(input))
                {
                    Console.WriteLine("請重新輸入!");
                    continue;
                }

                return (input == 'y' || input == 'Y' || input == '是');
            }
        }
        
        public int Income()
        {
            while (true)
            {
                Console.Write("請輸入您的年收入: ");
                string incomeTemp = Console.ReadLine();
                if (int.TryParse(incomeTemp, out int income))
                {
                    income = (income < 10000) ? income *= 10000 : income;
                    return income;
                }
                else
                    Console.WriteLine("輸入格式錯誤");
            }
        }
    }
}
