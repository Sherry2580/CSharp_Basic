using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 老鼠走迷宮_沿牆法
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

        static int[,] solution = new int[10, 10];   // 為了配合PrintStep()畫圖呈現老鼠足跡的 matrix
        static void Main(string[] args)
        {
            // 照著此規則判斷能不能走: (右/下/左/上) (右/下/左/上) (右/下/左/上) (右/下/左/上) 右 右 右 右 

            if (SloveMaze(0, 0))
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
            if (x == 9 && y == 9)   // 抵達終點
                return true;

            if (SuccessCondiction(x, y))
            {
                solution[x, y] = 1; // 紀錄老鼠此次經過的足跡，用來畫圖
                maze[x, y] = 9999; // 走過了，迷宮矩陣此座標設為 9999
                // 0是可以走，1是不能走，9999是走過了不能再走

                if (SloveMaze(x, y + 1))    //先右 (x, y+1)
                    return true;
                if (SloveMaze(x + 1, y))    //再下 (x+1, y)
                    return true;
                if (SloveMaze(x, y - 1))    //再左 (x, y-1)
                    return true;
                if (SloveMaze(x - 1, y))    //再上 (x-1, y)
                    return true;

                solution[x, y] = 0; // 某個座標的右下走上都試完了不能走了，所以要把此座標變回 solution[x, y] = 0，在畫圖時才會由ｏ變回．
                // 但 maze[x, y] 沒有要變回0因為這個座標確定是死路了所以就繼續標9999表示走過了不要再走
            }
            return false;
        }
        static bool SuccessCondiction(int x, int y)
        {
            // 出界 或 不能走(走過的路 or 牆)
            if (x < 0 || y < 0 || x >= 10 || y >= 10 || maze[x, y] != 0) // 因為有可能是9999代表走過了所以判斷式不能用maze[x, y] == 1
                return false;

            // 一般可走的路
            else
                return true;
        }

        // 印出整個迷宮+老鼠足跡
        static void PrintStep()
        {
            Console.Clear();
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (solution[i, j] == 1)
                    {
                        Console.Write("ｏ"); // 老鼠每次經過的足跡，最後會呈現出老鼠沿牆法所找到的最佳路線
                    }
                    else if (maze[i, j] == 1)
                    {
                        Console.Write("██"); // 牆，不會變動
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
