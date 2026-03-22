using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.RSA_Basic
{
    class Modular_Inverse
    {
        /// <summary>
        /// 拡張ユークリッドについて
        /// [ベース]
        /// 整数 A , B を用いた一次方程式 Ax + By = gcd(A, B) の整数解 x , y を求める。
        /// 
        /// [オプション]
        /// 拡張ユークリッドでAx + My = gcd(A,M) を求め、
        /// gcd = 1 なら逆元が解xとして求まる。
        /// gcd > 1 なら一次合同方程式の解を構成する。しかし、このx,yはAx≡B(modM)を満たすものではない。
        /// 解とするにはB/(gcd(A,M))倍する必要がある。
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long M = long.Parse(line[0]);
            long A = long.Parse(line[1]);

            var c = ExEuclidean(A, M, out long x, out long y);
            if (x < 0) while (x < 0) { x += M; }

            Console.WriteLine(x.ToString());

        }

        static long ExEuclidean(long a, long b, out long x, out long y)
        {
            long c = a;

            if (b != 0)
            {
                c = ExEuclidean(b, a % b, out y, out x);
                y = y - (a / b) * x;
            }
            else
            {
                x = 1;
                y = 0;
            }

            return c;
        }

        // フェルマーの小定理での解法
        // Mが素数であるときのみ有効
        // b^M-2 % M = 逆元
        //long N = M - 2;
        //long temp = A;
        //while (N > 0)
        //{
        //    if ((N & 1) == 1)
        //    {
        //        A = A * temp % M;
        //    }

        //    temp = temp * temp % M;
        //    N >>= 1;
        //}
    }
}
