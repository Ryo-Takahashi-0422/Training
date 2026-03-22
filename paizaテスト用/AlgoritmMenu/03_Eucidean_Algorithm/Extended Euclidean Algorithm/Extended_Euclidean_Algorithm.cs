using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Extended_Euclidean_Algorithm
{
    class Extended_Euclidean_Algorithm
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long A = long.Parse(line[0]);
            long B = long.Parse(line[1]);
            long x, y;
            var g = extGCDlong(A, B, out x, out y);

            Console.Write($"{x} {y}");
        }

        static long GCD(long a, long b)
        {
            while (b != 0)
            {
                var g = a % b;
                a = b;
                b = g;
            }

            return a;
        }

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

        /// 任意のa,bにおいて次の式が成り立つ
        /// ax + by = c (cはgcd) ...基本式
        /// → by + (a mod b)x= c ...①再帰呼び出しする互助式...
        /// 互除法により、関数定義と再帰呼び出しで引数の順序を入れ替えるためby...から記述している。

        /// さらにa = (floor(a/b) * b) + (a mod b)より①式を変形して
        /// → (a - (floor(a/b) * b))x + by = c
        /// → ax + b(y - (floor(a/b) * x)
        /// → ax' + by' = c
        /// ただし x' = x, y' = y - (floor(a/b) * x ...②
        /// 毎回の互助法によって②式にてx', y'は更新されていく。

        /// ユークリッド互助法を繰り返す結果、x = 1, y = 0のときにcは求まる。
        /// また、その際のa,bは入力として得ている。
        /// ユークリッド互助法を実行した直後にy'を求める式を記述することで
        /// a, bを入力した場合のx', y'が最終的に求まる。
        /// そのため①式を関数とする場合、それぞれの計算段階でのx', y'を
        /// 参照引数またはポインタで、値が更新されるよう引数を設定する
        static long extGCDlong(long a, long b, out long _x, out long _y)
        {
            var c = a;
            if (b != 0)
            {
                c = extGCDlong(b, a % b, out _y, out _x);
                _y = _y - (a / b) * _x;
            }
            else
            {
                _x = 1;
                _y = 0;
            }

            return c;
        }
    }
}
