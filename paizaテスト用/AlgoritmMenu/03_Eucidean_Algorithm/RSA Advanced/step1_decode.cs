using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.RSA_Advanced
{
    class step1_decode
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long p = long.Parse(line[0]);
            long q = long.Parse(line[1]);
            long e = long.Parse(line[2]);
            long E = long.Parse(line[3]);

            long n = p * q;
            long n_ = (p - 1) * (q - 1);

            // d = e^-1である→拡張ユークリッドのxで求まる
            long d = ExEucidean(e, n_, out long x, out long y);
            d = x;
            d = (d + n_) % n_;

            // E^dを求める
            long M = ModPow(E, d, n);

            char code = (char)M;

            Console.WriteLine(code.ToString());
        }

        static long ExEucidean(long a, long b, out long x, out long y)
        {
            var c = a;

            if (b != 0)
            {
                c = ExEucidean(b, a % b, out y, out x);
                y = y - (a / b) * x;
            }
            else
            {
                x = 1;
                y = 0;
            }

            return c;
        }

        static long ModMul(long a, long e, long mod)
        {
            long result = 0;
            a %= mod;
            while (e > 0)
            {
                if ((e & 1) == 1)
                {
                    result += +a;
                    result %= mod;
                }

                a <<= 1;
                a %= mod;
                e >>= 1;
            }

            return result;
        }

        static long ModPow(long a, long e, long mod)
        {
            long result = 1;
            a %= mod;

            while (e > 0)
            {
                if ((e & 1) == 1)
                {
                    result = ModMul(result, a, mod);
                }

                a = ModMul(a, a, mod);
                e >>= 1;
            }

            return result;
        }
    }
}
