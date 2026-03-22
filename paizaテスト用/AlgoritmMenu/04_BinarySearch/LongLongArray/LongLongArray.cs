using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.BinarySearch.LongLongArray
{
    class LongLongArray
    {
        /// <summary>
        /// 数列 A = (A_1, A_2, ..., A_n) と数列 B = (B_1, B_2, ..., B_m) が与えられます。
        ///これらの数列を用いて、n 行 m 列のマス目に数を書き込むことを考えます。
        ///具体的には、i 行 j 列目(1 ≦ i ≦ n, 1 ≦ j ≦ m) に |A_i - B_j| を書き込みます。
        ///表に書き込まれる数は全部で n*m 個ありますが、それらを小さいほうから並べたとき 
        ///k 番目にくる値を求めてください。
        ///
        /// 〇入力される値
        /// n
        /// A_1 A_2...A_n
        /// m
        /// B_1 B_2 ... B_m
        /// k
        /// 
        /// 〇期待する出力
        /// 表に書き込まれる数を小さいほうから並べたときに k 番目にくる値を出力してください。
        /// 
        /// 
        /// 〇条件
        /// すべてのテストケースにおいて、以下の条件をみたします。
        /// 入力はすべて整数
        /// 1 ≦ n ≦ 30,000
        ///-10^8 ≦ A_i ≦ 10^8 (1 ≦ i ≦ n)
        /// 1 ≦ m ≦ 30,000
        /// -10^8 ≦ B_i ≦ 10^8 (1 ≦ i ≦ m)
        /// 1 ≦ k ≦ n* m
        /// 
        /// 〇入力例1
        /// 5
        /// 0 1 2 3 4
        /// 4
        /// -3 -1 1 3
        /// 12
        /// 
        /// 〇出力例1
        /// 3
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long n = long.Parse(line[0]);

            line = Console.ReadLine().Split();
            long[] a = new long[n];
            for (long i = 0; i < n; i++)
            {
                a[i] = long.Parse(line[i]);
            }

            line = Console.ReadLine().Split();
            long m = long.Parse(line[0]);

            line = Console.ReadLine().Split();
            long[] b = new long[m];
            for (long i = 0; i < m; i++)
            {
                b[i] = long.Parse(line[i]);
            }
            b = b.OrderBy(x => x).ToArray();

            line = Console.ReadLine().Split();
            long k = long.Parse(line[0]);

            long left = -1;
            // -10^8 <= A_i <= 10^8より100000000 + 100000000 が上界になる
            long right = 200000000;

            // f(x) = {(i,j) ∣∣ Ai ​− Bj ​∣ ≤x}と定義
            // f(left) < k, f(right) >= k
            // left, rightは整数のため、差が最も縮まるときに連続となる。
            // →right - left = 1のとき、それ以上の探索は無意味である。
            while (right - left > 1)
            {
                long mid = (left + right) / 2;
                long smaller = 0;

                for (int i = 0; i < n; i++)
                {
                    // ∣Ai​−Bj​∣ ≤ x ⇔ ai ​− x ≤ bj ​≤ ai​ + xと変形した上で
                    // b数列において、ai + xを超えるインデクスから ai - xとなるインデクスの
                    // 差を取ることで、bjの個数を得る。
                    // これをsmallerに累積していき、ターゲット数であるkと比較していく
                    smaller += UpperBound(b, a[i] + mid) - LowerBound(b, a[i] - mid);
                }

                // 該当する個数がターゲット未満である→midが小さすぎてヒットする個数が足りない
                // →leftを狭める
                if (smaller < k)
                {
                    left = mid;
                }
                else
                {
                    right = mid;
                }
            }

            Console.Write(right.ToString());
        }

        /// <summary>
        /// targetより大きい最初の要素のインデックスを返す
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static long UpperBound(long[] array, long target)
        {
            long low = 0, high = array.Length;
            while (low < high)
            {
                long mid = low + (high - low) / 2;
                // target以下→右側を探索
                // CompareToは()内に比べて大きいと1, 小さいと-1、同じだと0を返す
                if (array[mid].CompareTo(target) <= 0) low = mid + 1;
                else high = mid;
            }
            return low;
        }

        /// <summary>
        /// target以上の最初の要素のインデックスを返す
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static long LowerBound(long[] array, long target)
        {
            long low = 0, high = array.Length;
            while (low < high)
            {
                long mid = low + (high - low) / 2;
                // target以上→左側を探索
                if (array[mid].CompareTo(target) < 0) low = mid + 1;
                else high = mid;
            }
            return low;
        }
    }
}
