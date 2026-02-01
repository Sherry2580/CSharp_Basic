using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using 迷宮生成;

namespace 老鼠走迷宮_特雷莫
{
    internal class Program
    {
        // 迷宮(0可以走1不能走)
        // 從座標(0,0)開始走到(9,9)是出口
        // 走到死路可以往回走找新的出路
        static int[,] maze = {
        { 0, 0, 1, 1, 1, 1, 1, 1, 1, 1 },
        { 1, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
        { 1, 0, 1, 1, 1, 0, 1, 1, 1, 1 },
        { 1, 0, 0, 0, 1, 0, 0, 0, 0, 1 },
        { 1, 1, 1, 0, 1, 0, 1, 0, 1, 1 },
        { 1, 0, 0, 1, 0, 0, 1, 0, 0, 1 },
        { 1, 1, 1, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 1, 1, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 1, 1, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 1, 1, 1, 1, 1, 1, 1, 0, 0 },
    };

        static int[,] solution = new int[9, 9];   // 為了配合PrintStep()畫圖呈現老鼠足跡的 matrix
        static void Main(string[] args)
        {
            // 照著此規則判斷能不能走: (右/下/左/上) (右/下/左/上) (右/下/左/上) (右/下/左/上) 右 右 右 右 
            maze = Maze.CreateMaze();
            if (SloveMaze(0, 1))
            {
                Console.WriteLine($"恭喜!走出迷宮!");
            }
            else
            {
                Console.WriteLine($"這個迷宮沒有任何可以到達終點的路徑");
            }
            Console.ReadKey();
        }


        static bool SloveMaze(int x, int y)
        {
            PrintStep();    // 下面有遞迴所以每次遞迴下去都會印出一張圖
            if (x == 8 && y == 7)   // 抵達終點
                return true;

            if (SuccessCondiction(x, y))
            {
                solution[x, y] += 1; // 紀錄老鼠此次經過的足跡，用來畫圖

                if (SloveMaze(x, y + 1))    //先右 (x, y+1)
                    return true;
                if (SloveMaze(x + 1, y))    //再下 (x+1, y)
                    return true;
                if (SloveMaze(x, y - 1))    //再左 (x, y-1)
                    return true;
                if (SloveMaze(x - 1, y))    //再上 (x-1, y)
                    return true;

            }
            return false;
        }
        static bool SuccessCondiction(int x, int y)
        {
            // 出界 或 不能走(走過的路 or 牆)
            if (x < 0 || y < 0 || x >= 9 || y >= 9)
                return false;
            if (maze[x, y] == 1)
                return false;
            if (solution[x, y] >= 2)
                return false;

            // 一般可走的路
            else
                return true;
        }

        // 印出整個迷宮+老鼠足跡
        static void PrintStep()
        {
            Console.Clear();
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (maze[i, j] == 1)
                    {
                        Console.Write("██"); // 牆，不會變動
                    }
                    else if (solution[i, j] == 1)
                    {
                        Console.Write("ｏ"); // 老鼠每次經過的足跡，最後會呈現出老鼠沿牆法所找到的最佳路線
                    }
                    else if (solution[i, j] == 2)
                    {
                        Console.Write("Ｘ");
                    }

                    else
                    {
                        Console.Write("．"); // 一開始．是顯示出所有可以走的路，中間有可能會有ｏ變回．的情況(因為老鼠發現走到死路調頭的時候)
                    }
                }
                Console.WriteLine();
            }
            Thread.Sleep(200);
        }

    }
}
