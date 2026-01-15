using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 老鼠走迷宮_普萊吉
{
    internal class Program
    {
        static int[,] maze = {
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 1, 1, 1, 1, 1, 1, 0, 0 },
            { 0, 0, 1, 0, 0, 0, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 1, 1, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 1, 1, 0, 1, 0, 0 },
            { 0, 0, 1, 0, 0, 0, 0, 1, 0, 0 },
            { 0, 0, 1, 1, 1, 1, 0, 1, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
        };

        //1. 前方沒牆 : 直接往主要方向前進
        //2. 前方有牆 : 開始沿牆走，同時記錄轉彎角度（累積）
        //左轉：+1 右轉：−1
        //3. 當同時滿足以下兩個條件，才能離開牆，回到往主要方向前進：
        //角度累積回到 0
        //面向方向 == 主要前進方向(有路可走)

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            if (SloveMaze(3, 1, 0))
            {
                Console.WriteLine($"恭喜!走出迷宮!");
            }
            else
            {
                Console.WriteLine($"這個迷宮沒有任何可以到達終點的路徑");
            }
        }

        static bool SloveMaze(int x, int y, int angle)
        {
            // 方向：0=右 1=下 2=左 3=上
            int[] dirX = { 0, 1, 0, -1 };
            int[] dirY = { 1, 0, -1, 0 };

            int dir = 0;               // 主要前進方向：右
            bool isFollowWall = false;    // 要沿牆走嗎

            while (!(x == 9 && y == 9))
            {
                PrintStep(x, y);

                int nowX = x + dirX[dir];
                int nowY = y + dirY[dir];

                // 直走模式
                if (!isFollowWall)
                {
                    // 前方沒牆 -> 直接往主要方向前進
                    if (!IsWall(nowX, nowY))
                    {
                        x = nowX;
                        y = nowY;
                    }
                    else
                    {
                        // 前方有牆 -> 進入沿牆模式
                        isFollowWall = true;

                        dir = (dir + 1) % 4; // 右轉開始貼牆
                        angle -= 1;
                    }
                }
                // 沿牆走
                else
                {
                    int leftDir = (dir + 3) % 4;
                    int lx = x + dirX[leftDir];
                    int ly = y + dirY[leftDir];

                    // 若老鼠的左方有路 -> 左轉(回原始主要前進方向)
                    if (!IsWall(lx, ly))
                    {
                        dir = leftDir;
                        angle += 1;
                        x = lx;
                        y = ly;
                    }
                    // 前方有路 -> 直走
                    else if (!IsWall(nowX, nowY))
                    {
                        x = nowX;
                        y = nowY;
                    }
                    // 否則 -> 右轉
                    else
                    {
                        dir = (dir + 1) % 4;
                        angle -= 1;
                    }

                    // 是否可以離開牆
                    if (angle == 0 && dir == 0)
                    {
                        if (!IsWall(x + dirX[0], y + dirY[0]))  // 如果回到原本主要前進方向(右)不會撞牆的話
                        {
                            isFollowWall = false;   // 可以離開牆
                        }
                    }

                }
            }
            return true;
        }
        static bool IsWall(int x, int y)
        {
            if (x < 0 || y < 0 || x >= 10 || y >= 10 || maze[x, y] == 1)
                return true;
            else
                return false;
        }


        // 印出整個迷宮+老鼠足跡
        static void PrintStep(int px, int py)
        {
            Console.SetCursorPosition(0, 0);    // 游標歸零，這樣畫面閃爍會少一點
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == px && j == py) Console.Write("🐭");
                    else if (maze[i, j] == 1) Console.Write("██");
                    else if (i == 9 && j == 9) Console.Write("🏁"); // 標示終點
                    else Console.Write("．");
                }
                Console.WriteLine();
            }
            Thread.Sleep(500);
        }
    }
}