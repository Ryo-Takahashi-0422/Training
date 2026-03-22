using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// 自然数 N が与えられます。
    /// N をいくつかの素数の和で表すとき、その和を構成する素数の個数の最小値を出力してください。
    /// </summary>
    class Step5
    {
        /// <summary>
        /// DP解法
        /// iをN以下の整数とし、Nまでのdp[i]を算出する。
        /// dp[i]は、iの最小個数での素数和である。
        /// iが素数和で表せる(=iが素数でないなら　素数ならdp[i] = 1とする)ならば
        /// dp[i] = dp[i - prime] + 1となる。ここで、prime < iである。
        /// i以下の素数を全て試算するため、
        /// Minでdp[i], dp[i - prime] + 1を比較する必要がある。
        /// これをNまで順に繰り返せば、Nの最小個数での素数和が算出される
        /// 要は
        /// dp[i] = i を作る最小素数個数
        /// dp[i] = min(dp[i - p] + 1) (p は素数)
        /// </summary>
        static void Process()
        {
            var N = int.Parse(Console.ReadLine());

            bool[] isPrimes = new bool[N + 1];
            for (int i = 2; i <= N; i++)
            {
                isPrimes[i] = true;
            }

            for (int i = 2; i * i <= N; i++)
            {
                // エラトステネスの篩
                for (int j = i * 2; j <= N; j += i)
                {
                    isPrimes[j] = false;
                }
            }

            // Nが素数なら1個なので終了
            if (isPrimes[N])
            {
                Console.Write("1");
                return;
            }

            int index = 0;
            List<int> primes = new List<int>();
            foreach (var isPrime in isPrimes)
            {
                if (isPrime)
                {
                    primes.Add(index);
                }

                index++;
            }

            int[] dp = new int[N + 1];

            for (int i = 0; i <= N; i++)
            {
                dp[i] = N + 1;
            }

            for (int i = 2; i <= N; i++)
            {
                // prime
                if (isPrimes[i])
                {
                    dp[i] = 1;
                    continue;
                }

                foreach (var prime in primes)
                {
                    if (prime > i)
                    {
                        break;
                    }
                    dp[i] = Math.Min(dp[i], dp[i - prime] + 1);
                }
            }

            Console.Write(dp[N].ToString());
        }

        // 自力：貪欲法的解法
        // こっちのほうが早いが、処理が複雑。

        //static void Process()
        //{
        //    var N = int.Parse(Console.ReadLine());

        //    bool[] isPrimes = new bool[N + 1];
        //    for (int i = 2; i <= N; i++)
        //    {
        //        isPrimes[i] = true;
        //    }

        //    for (int i = 2; i * i <= N; i++)
        //    {
        //        // エラトステネスの篩
        //        for (int j = i * 2; j <= N; j += i)
        //        {
        //            isPrimes[j] = false;
        //        }
        //    }

        //    // Nが素数なら1個なので終了
        //    if (isPrimes[N])
        //    {
        //        Console.Write("1");
        //        return;
        //    }

        //    int index = 0;
        //    List<int> primes = new List<int>();
        //    foreach (var isPrime in isPrimes)
        //    {
        //        if (isPrime)
        //        {
        //            primes.Add(index);
        //        }

        //        index++;
        //    }

        //    int ans = 0;
        //    int minAns = int.MaxValue;
        //    int cnt = 0;
        //    var maxIndex = primes.Count() - 1;
        //    int target = N;
        //    while (true)
        //    {
        //        target -= primes[maxIndex];
        //        ans++;
        //        if (target == 0)
        //        {
        //            minAns = Math.Min(minAns, ans);

        //            if (minAns == 2)
        //              break;
        //        }

        //        if (target < 2)
        //        {
        //            target = N;
        //            cnt++;
        //            ans = 0;
        //            maxIndex = primes.Count() - 1 - cnt;
        //            if (maxIndex < 0)
        //            {
        //                break;
        //            }
        //        }
        //        else
        //        {
        //            int primesIndex = 0;
        //            foreach (var prime in primes)
        //            {
        //                if (target < prime)
        //                {
        //                    maxIndex = primesIndex - 1;
        //                    break;
        //                }

        //                primesIndex++;
        //            }
        //        }


        //    }

        //    Console.Write(minAns.ToString());
        //}
    }
}
