using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Prime_Final
    {
        // ミラーロビン
        static void Process()
        {
            int T = int.Parse(Console.ReadLine());

            for (int i = 0; i < T; i++)
            {
                long n = long.Parse(Console.ReadLine());
                Console.WriteLine(IsPrime(n) ? "pass" : "failure");
            }
        }
        // 64bit整数用の決定論的 Miller–Rabin
        static bool IsPrime(long n)
        {
            if (n < 2) return false;
            if (n == 2 || n == 3) return true;
            if (n % 2 == 0) return false;

            long d = n - 1;
            int s = 0;
            while ((d & 1) == 0)
            {
                d >>= 1;
                s++;
            }

            long[] bases = { 2, 3, 5, 7, 11, 13, 17 };

            foreach (long a in bases)
            {
                if (a >= n) continue;

                long x = ModPow(a, d, n);
                if (x == 1 || x == n - 1) continue;

                bool composite = true;
                for (int r = 1; r < s; r++)
                {
                    x = MulMod(x, x, n);
                    if (x == n - 1)
                    {
                        composite = false;
                        break;
                    }
                }

                if (composite) return false;
            }

            return true;
        }

        // (a * b) % mod  をオーバーフローせずに計算
        static long MulMod(long a, long b, long mod)
        {
            long result = 0;
            a %= mod;

            while (b > 0)
            {
                if ((b & 1) == 1)
                    result = (result + a) % mod;

                a = (a << 1) % mod;
                b >>= 1;
            }

            return result;
        }

        // a^e % mod （繰り返し二乗法）
        static long ModPow(long a, long e, long mod)
        {
            long result = 1;
            a %= mod;

            while (e > 0)
            {
                if ((e & 1) == 1)
                    result = MulMod(result, a, mod);

                a = MulMod(a, a, mod);
                e >>= 1;
            }

            return result;
        }

        // フェルマーテスト
        //static void Process()
        //{
        //    var line = Console.ReadLine().Split();
        //    int N = int.Parse(line[0]);
        //    long m = 2;

        //    for (int k = 0; k < N; k++)
        //    {
        //        long X = long.Parse(Console.ReadLine());

        //        // 手順2：2で割れるなら合成数（2以外）
        //        if (X != 2 && X % m == 0)
        //        {
        //            Console.WriteLine("failure");
        //            continue;
        //        }

        //        // 手順3：2^(X-1) mod X を高速計算
        //        long felmat = ModPow(m, X - 1, 1000003);

        //        if (felmat == 1)
        //            Console.WriteLine("pass");
        //        else
        //            Console.WriteLine("failure");
        //    }
        //}
        //static long ModPow(long a, long e, long mod)
        //{
        //    long result = 1;
        //    long baseVal = a % mod;

        //    while (e > 0)
        //    {
        //        if ((e & 1) == 1)
        //            result = (result * baseVal) % mod;

        //        baseVal = (baseVal * baseVal) % mod;
        //        e >>= 1;
        //    }

        //    return result;
        //}


        // ルート法
        //static void Process()
        //{
        //    var line = Console.ReadLine().Split();
        //    long N = long.Parse(line[0]);
        //    long m = 2;

        //    for (int k = 0; k < N; k++)
        //    {
        //        bool isPrime = true;
        //        line = Console.ReadLine().Split();
        //        var X = long.Parse(line[0]);

        //        for (int i = 2; i * i <= X; i++)
        //        {
        //            if (X % i == 0)
        //            {
        //                isPrime = false;
        //                break;
        //            }
        //        }

        //        if (isPrime)
        //        {
        //            Console.WriteLine("pass");
        //        }
        //        else
        //        {
        //            Console.WriteLine("failure");
        //        }
        //    }
        //}
    }
}
