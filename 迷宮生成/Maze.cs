using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 迷宮生成
{
    public class Maze
    {
        static int[,] maze;
        static bool[,] IsVisited;
        public static int[,] CreateMaze()
        {
            InitializeMaze();
            GenerateMaze(1, 1);

            maze[0, 1] = 0; // 入口
            maze[1, 1] = 0;
            maze[8, 7] = 0; // 出口
            maze[7, 7] = 0;

            return maze;
        }

        static int[,] InitializeMaze()
        {
            maze = new int[9, 9];
            IsVisited = new bool[9, 9];
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    if (x % 2 == 1 && y % 2 == 1)
                        maze[x, y] = 0;
                    else
                        maze[x, y] = 1;
                }
            }
            return maze;
        }
        static void GenerateMaze(int x, int y)
        {
            if (x == 9 && y == 9)
            { return; }

            IsVisited[x, y] = true;
            int[,] dir = new int[,]
            {
            // 上下左右
            { 0, -2 },
            { 0, 2 },
            { -2, 0 },
            { 2, 0 },
            };
            // random
            Random random = new Random(Guid.NewGuid().GetHashCode());

            for (int i = 0; i < 4; i++)
            {
                int num = random.Next(4);
                int nowX = x + dir[num, 0];
                int nowY = y + dir[num, 1];
                if (Success(nowX, nowY) && !IsVisited[nowX, nowY])
                {
                    maze[x + dir[num, 0] / 2, y + dir[num, 1] / 2] = 0;
                    GenerateMaze(nowX, nowY);
                }
            }
        }
        static bool Success(int x, int y)
        {
            if (x < 0 || x >= 9 || y < 0 || y >= 9)
                return false;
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
                    else
                    {
                        Console.Write("  ");
                    }
                }
                Console.WriteLine();
            }
            Thread.Sleep(200);
        }
    }
}
