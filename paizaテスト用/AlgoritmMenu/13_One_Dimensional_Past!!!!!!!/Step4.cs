using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// エラトステネスの篩を使う問題　復習、自力コード
    /// </summary>
    class Step4
    {
        static void Process()
        {
            var N = int.Parse(Console.ReadLine());

            bool[] primes = new bool[N + 1];
            for (int i = 2; i <= N; i++)
            {
                primes[i] = true;
            }

            for (int i = 2; i * i <= N; i++)
            {
                // エラトステネスの篩
                for (int j = i * 2; j <= N; j += i)
                {
                    primes[j] = false;
                }
            }

            int cnt = primes.Where(x => x == true).ToArray().Count();
            Console.Write(cnt.ToString());
        }
    }
}
