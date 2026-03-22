using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用
{
    class PaizaA_rankUp_Hebi
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int H = int.Parse(line[0]);
            int W = int.Parse(line[1]);
            int sy = int.Parse(line[2]);
            int sx = int.Parse(line[3]);
            int N = int.Parse(line[4]);

            string dir = "N";

            string[,] mass = new string[H, W];

            for (int i = 0; i < H; i++)
            {
                line = Console.ReadLine().Split();
                for (int j = 0; j < W; j++)
                {
                    mass[i, j] = line[0][j].ToString();
                }
            }

            double angle = 0;

            if (dir == "N") angle = Math.PI / 2;

            string move = "";
            int val = 0;

            bool isContinue = true;
            int oldVal = 0;
            int tempOldVal = 0;

            for (int i = 0; i < N; i++)
            {
                if (!isContinue)
                {
                    break;
                }
                line = Console.ReadLine().Split();
                val = int.Parse(line[0]);
                move = line[1];

                int offsetX = (int)Math.Cos(angle);
                int offsetY = (int)Math.Sin(angle);
                tempOldVal = oldVal;
                for (int j = 0; j < val - tempOldVal; j++)
                {
                    if (sy - offsetY < 0)
                    {
                        sy = 0;
                        //Console.WriteLine($"{sy} {sx}");
                        Console.WriteLine($"Stop");
                        isContinue = false;
                        break;
                    }
                    else if (sy - offsetY > H - 1)
                    {
                        sy = H;
                        //Console.WriteLine($"{sy} {sx}");
                        Console.WriteLine($"Stop");
                        isContinue = false;
                        break;
                    }

                    if (sx + offsetX < 0)
                    {
                        sx = 0;
                        //Console.WriteLine($"{sy} {sx}");
                        Console.WriteLine($"Stop");
                        isContinue = false;
                        break;
                    }
                    else if (sx + offsetX > W - 1)
                    {
                        sy = W;
                        //Console.WriteLine($"{sy} {sx}");
                        Console.WriteLine($"Stop");
                        isContinue = false;
                        break;
                    }

                    if (mass[sy - offsetY, sx + offsetX] == "#")
                    {
                        //Console.WriteLine($"{sy} {sx}");
                        Console.WriteLine($"Stop");
                        isContinue = false;
                        break;
                    }

                    sy = sy - offsetY;
                    sx = sx + offsetX;
                    oldVal++;
                    Console.WriteLine($"{sy} {sx}");
                }

                if (!isContinue)
                {
                    break;
                }

                if (move == "R") angle -= Math.PI / 2;
                else angle += Math.PI / 2;
                offsetX = (int)Math.Cos(angle);
                offsetY = (int)Math.Sin(angle);

                if (sy - offsetY < 0)
                {
                    sy = 0;
                    //  Console.WriteLine($"{sy} {sx}");
                    Console.WriteLine($"Stop");
                    isContinue = false;
                    break;
                }
                else if (sy - offsetY > H - 1)
                {
                    sy = H;
                    // Console.WriteLine($"{sy} {sx}");
                    Console.WriteLine($"Stop");
                    isContinue = false;
                    break;
                }

                if (sx + offsetX < 0)
                {
                    sx = 0;
                    // Console.WriteLine($"{sy} {sx}");
                    Console.WriteLine($"Stop");
                    isContinue = false;
                    break;
                }
                else if (sx + offsetX > W - 1)
                {
                    sy = W;
                    //Console.WriteLine($"{sy} {sx}");
                    Console.WriteLine($"Stop");
                    isContinue = false;
                    break;
                }

                if (mass[sy - offsetY, sx + offsetX] == "#")
                {
                    // Console.WriteLine($"{sy} {sx}");
                    Console.WriteLine($"Stop");
                    isContinue = false;
                    break;
                }

                sy = sy - offsetY;
                sx = sx + offsetX;
                oldVal++;
                Console.WriteLine($"{sy} {sx}");
            }
        }
    }
}
