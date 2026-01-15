
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CSharp基礎教學 // 預設會與專案名稱相同
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 10/25
            //[] => true
            //() => true
            //)( => false
            //[()] => true
            //[)(] = false;
            //{(]} => false;
            //}{ => false;
            //{[()]} => true;
            Console.Write("輸入待驗證的括號: ");
            string input = Console.ReadLine();
            if (IsValid(input))
                Console.WriteLine("true");
            else
                Console.WriteLine("false");


        }
        public static bool IsValid(string s)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in s)
            {
                if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0)
                        return false;

                    char stackTop = stack.Pop();
                    if (c == ')' && stackTop != '(')
                        return false;
                    if (c == '}' && stackTop != '{')
                        return false;
                    if (c == ']' && stackTop != '[')
                        return false;
                }
                else
                {
                    stack.Push(c);
                }
            }
            return stack.Count == 0;
        }
    }
}
