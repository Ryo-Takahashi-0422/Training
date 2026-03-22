using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.CommonDivisor
{
    class PrimeFactorization
    {
        static void Process()
        {
            int N = int.Parse(Console.ReadLine());
            int Cnt = 0;
            for (int i = 2; i * i <= N;)
            {
                if (N % i == 0)
                {
                    N /= i;
                    Cnt++;
                    Console.WriteLine(i);
                }
                else
                {
                    i++;
                }
            }
            Cnt++;
            Console.Write(N.ToString());
        }
    }
}
