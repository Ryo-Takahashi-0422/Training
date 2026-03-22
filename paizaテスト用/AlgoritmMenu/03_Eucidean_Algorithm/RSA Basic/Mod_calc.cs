using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.RSA_Basic
{
    class Mod_calc
    {
        // +,-.*,^の計算をmodと行う
        // -になるケースは+になるまでNを加算していく
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);

            line = Console.ReadLine().Split();
            long A = long.Parse(line[0]);
            string cal = line[1];
            long B = long.Parse(line[2]);

            long m = 0;

            if (cal == "+")
            {
                m = (A + B) % N;
            }
            else if (cal == "-")
            {
                m = (A - B) % N;
            }
            else if (cal == "*")
            {
                m = (A * B) % N;
            }
            // 累乗
            else
            {
                m = A;

                for (int i = 2; i <= B; i++)
                {
                    m *= A;
                    m %= N;
                }
            }

            if (m < 0) while (m < 0) { m += N; }

            Console.Write(m.ToString());
        }
    }
}
