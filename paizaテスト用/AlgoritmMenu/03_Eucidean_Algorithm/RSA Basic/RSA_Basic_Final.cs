using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.RSA_Basic
{
    class RSA_Basic_Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long p = long.Parse(line[0]);
            long q = long.Parse(line[1]);
            long e = long.Parse(line[2]);
            long M = long.Parse(line[3]);

            long n = p * q;
            long n_ = (p - 1) * (q - 1);

            // dはeの逆元
            ExEucidean(e, n_, out long x, out long y);

            // x% n_は負の可能性あり
            // → n_加算
            // 元が正ならmodを超えるので、mod n_しておく
            long d = (x % n_ + n_) % n_;
            Console.WriteLine(d.ToString());

            // M^eを繰り返し二乗法で求める
            long E = ModPow(M, e, n);
            Console.WriteLine(E.ToString());

            // E^dを求める
            long ed = ModPow(E, d, n);
            Console.WriteLine(ed.ToString());
        }

        /// <summary>
        /// 拡張ユークリッド
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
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

        /// <summary>
        /// オーバーフロー防止
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="mod"></param>
        /// <returns></returns>
        static long MulMod(long a, long b, long mod)
        {
            // 足し算の初期値なので0開始であることに注意
            long r = 0;
            a %= mod;

            while (b > 0)
            {
                if ((b & 1) == 1)
                {
                    r += a;
                    r %= mod;
                }
                // a, 2a, 4a, 8a...としていく。繰り返し二乗法の加算バージョン
                a <<= 1;
                a %= mod;
                b >>= 1;
            }

            return r;
        }

        /// <summary>
        /// 繰り返し二乗法
        /// </summary>
        /// <param name="a"></param>
        /// <param name="e"></param>
        /// <param name="mod"></param>
        /// <returns></returns>
        static long ModPow(long a, long e, long mod)
        {
            long r = 1;
            a %= mod;
            while (e > 0)
            {
                if ((e & 1) == 1)
                {
                    r = MulMod(r, a, mod); // a,rでもOK。順不同
                }

                a = MulMod(a, a, mod);

                e >>= 1;
            }

            return r;
        }
    }
}
