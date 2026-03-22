using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Reverse_Final
    {
        static string[,] mass;
        static int H, W;

        static void Process()
        {
            var line = Console.ReadLine().Split();
            H = int.Parse(line[0]);
            W = int.Parse(line[1]);
            int N = int.Parse(line[2]);
            int p = int.Parse(line[3]);
            int Y = 0;
            int X = 0;

            // マス作成
            mass = new string[H, W];

            for (int i = 0; i < H; i++)
            {
                var massInfo = Console.ReadLine();
                for (int j = 0; j < W; j++)
                {
                    mass[i, j] = massInfo[j].ToString();
                }
            }

            for (int i = 0; i < p; i++)
            {
                line = Console.ReadLine().Split();
                int player = int.Parse(line[0]);
                Y = int.Parse(line[1]);
                X = int.Parse(line[2]);

                mass[Y, X] = player.ToString();

                // 十字
                CheckCrossLine(Y, X, "*", player.ToString());

                // 斜め
                CheckDiagonal(Y, X, "*", player.ToString());
            }


            for (int i = 0; i < H; i++)
            {
                for (int j = 0; j < W; j++)
                {
                    Console.Write(mass[i, j]);
                    if (j == W - 1)
                    {
                        Console.WriteLine("");
                    }
                }
            }
        }

        /// <summary>
        /// 十字処理・チェック
        /// </summary>
        static void CheckCrossLine(int y, int x, string symbol, string player)
        {
            // 最短の←
            CheckLeft(y, x, symbol, player);

            // 最短の→
            CheckRight(y, x, symbol, player);

            // 最短の↑
            CheckUp(y, x, symbol, player);

            // 最短の↓
            CheckDown(y, x, symbol, player);
        }

        /// <summary>
        /// 最短の←
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckLeft(int y, int x, string symbol, string player)
        {
            int endNum = -1;

            for (int i = x - 1; i >= 0; i--)
            {
                if (mass[y, i] == "#")
                {
                    endNum = -1;
                    break;
                }
                if (mass[y, i] == symbol || mass[y, i] == player)
                {
                    endNum = i;
                    break;
                }
            }
            if (endNum != -1)
            {
                for (int i = x; i > endNum; i--)
                {
                    mass[y, i] = player;
                }
            }

        }

        /// <summary>
        /// 最短の→
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckRight(int y, int x, string symbol, string player)
        {
            int endNum = -1;

            for (int i = x + 1; i < W; i++)
            {
                if (mass[y, i] == "#")
                {
                    endNum = -1;
                    break;
                }
                if (mass[y, i] == symbol || mass[y, i] == player)
                {
                    endNum = i;
                    break;
                }
            }
            if (endNum != -1)
            {
                for (int i = x; i < endNum; i++)
                {
                    mass[y, i] = player;
                }
            }
        }

        /// <summary>
        /// 最短の↑
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckUp(int y, int x, string symbol, string player)
        {
            int endNum = -1;

            for (int i = y - 1; i >= 0; i--)
            {
                if (mass[i, x] == "#")
                {
                    endNum = -1;
                    break;
                }
                if (mass[i, x] == symbol || mass[i, x] == player)
                {
                    endNum = i;
                    break;
                }
            }
            if (endNum != -1)
            {
                for (int i = y; i > endNum; i--)
                {
                    mass[i, x] = player;
                }
            }
        }

        /// <summary>
        /// 最短の↓
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckDown(int y, int x, string symbol, string player)
        {
            int endNum = -1;

            for (int i = y + 1; i < H; i++)
            {
                if (mass[i, x] == "#")
                {
                    endNum = -1;
                    break;
                }
                if (mass[i, x] == symbol || mass[i, x] == player)
                {
                    endNum = i;
                    break;
                }
            }
            if (endNum != -1)
            {
                for (int i = y; i < endNum; i++)
                {
                    mass[i, x] = player;
                }
            }
        }

        /// <summary>
        /// 斜め処理・チェック
        /// </summary>
        static void CheckDiagonal(int y, int x, string symbol, string player)
        {
            // 最短の左上
            CheckLeftUp(y, x, symbol, player);

            // 最短の右上
            CheckRightUp(y, x, symbol, player);

            // 最短の左下
            CheckLeftDown(y, x, symbol, player);

            // 最短の右下
            CheckRightDown(y, x, symbol, player);
        }

        /// <summary>
        /// 最短の左上
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckLeftUp(int y, int x, string symbol, string player)
        {
            int endX = -1;
            int endY = -1;
            int sy = y - 1;
            int sx = x - 1;

            while (sy >= 0 && sx >= 0)
            {
                if (mass[sy, sx] == "#")
                {
                    endY = -1;
                    endX = -1;
                    break;
                }
                if (mass[sy, sx] == symbol || mass[sy, sx] == player)
                {
                    endY = sy;
                    endX = sx;
                    break;
                }
                sy--;
                sx--;
            }
            if (endX != -1)
            {
                sy = y - 1;
                sx = x - 1;
                while (sy >= endY && sx >= endX)
                {
                    mass[sy, sx] = player;
                    sy--;
                    sx--;
                }
            }
        }

        /// <summary>
        /// 最短の右上
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckRightUp(int y, int x, string symbol, string player)
        {
            int endX = -1;
            int endY = -1;
            int sy = y - 1;
            int sx = x + 1;

            while (sy >= 0 && sx < W)
            {
                if (mass[sy, sx] == "#")
                {
                    endY = -1;
                    endX = -1;
                    break;
                }
                if (mass[sy, sx] == symbol || mass[sy, sx] == player)
                {
                    endY = sy;
                    endX = sx;
                    break;
                }
                sy--;
                sx++;
            }
            if (endX != -1)
            {
                sy = y - 1;
                sx = x + 1;
                while (sy >= endY && sx <= endX)
                {
                    mass[sy, sx] = player;
                    sy--;
                    sx++;
                }
            }
        }

        /// <summary>
        /// 最短の左下
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckLeftDown(int y, int x, string symbol, string player)
        {
            int endX = -1;
            int endY = -1;
            int sy = y + 1;
            int sx = x - 1;

            while (sy < H && sx >= 0)
            {
                if (mass[sy, sx] == "#")
                {
                    endY = -1;
                    endX = -1;
                    break;
                }
                if (mass[sy, sx] == symbol || mass[sy, sx] == player)
                {
                    endY = sy;
                    endX = sx;
                    break;
                }
                sy++;
                sx--;
            }
            if (endX != -1)
            {
                sy = y + 1;
                sx = x - 1;
                while (sy <= endY && sx >= endX)
                {
                    mass[sy, sx] = player;
                    sy++;
                    sx--;
                }
            }
        }

        /// <summary>
        /// 最短の右下
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <param name="symbol"></param>
        static void CheckRightDown(int y, int x, string symbol, string player)
        {
            int endX = -1;
            int endY = -1;
            int sy = y + 1;
            int sx = x + 1;

            while (sy < H && sx < W)
            {
                if (mass[sy, sx] == "#")
                {
                    endY = -1;
                    endX = -1;
                    break;
                }
                else if (mass[sy, sx] == symbol || mass[sy, sx] == player)
                {
                    endY = sy;
                    endX = sx;
                    break;
                }

                sy++;
                sx++;
            }
            if (endX != -1)
            {
                sy = y + 1;
                sx = x + 1;
                while (sy <= endY && sx <= endX)
                {
                    mass[sy, sx] = player;
                    sy++;
                    sx++;
                }
            }
        }
    }
}
