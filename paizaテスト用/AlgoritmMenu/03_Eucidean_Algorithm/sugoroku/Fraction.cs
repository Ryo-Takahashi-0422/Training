using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.sugoroku
{
    class Fraction
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long A = long.Parse(line[0]);
            long B = long.Parse(line[1]);
            string cal = line[2];
            long C = long.Parse(line[3]);
            long D = long.Parse(line[4]);

            long deno = B * D;
            long fracA = A * D;
            long fracC = C * B;

            long frac;

            // add
            if (cal == "+")
            {
                frac = fracA + fracC;
            }
            // sub
            else if (cal == "-")
            {
                frac = fracA - fracC;
            }
            // mul
            else if (cal == "*")
            {
                frac = fracA * fracC;
                deno *= deno;
            }
            // div
            else
            {
                frac = fracA * deno;
                deno = deno * fracC;
            }

            // 割り切れる場合
            if (frac % deno == 0)
            {
                Console.Write($"{frac / deno} 1");
            }
            // 割り切れない場合
            else
            {
                long g = GCD(frac, deno);
                if (g == -1)
                {
                    Console.Write($"{-frac / g} {-deno / g}");
                    return;
                }
                Console.Write($"{frac / g} {deno / g}");
            }

        }

        static long GCD(long a, long b)
        {
            while (b != 0)
            {
                long g = a % b;
                a = b;
                b = g;
            }

            return a;
        }
    }
}
