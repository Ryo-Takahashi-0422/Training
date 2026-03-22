using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.Strawberry_Battle
{
    /// <summary>
    /// N 個のセグメントに分かれている 1 次元のケーキがあり、i (1 ≦ i ≦ N) 番目のセグメントには
    /// A_i 個のイチゴが載っています。
    /// 切れ目を 2 つ選んで 3 つのケーキにわけたとき、3 つのケーキに乗っているイチゴの数のうち、
    /// 最大値と最小値の差の最小値を求めてください。
    /// </summary>
    class Final
    {
        static void Process()
        {
            int N = int.Parse(Console.ReadLine());
            long[] A = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long total = A.Sum();
            long l = 0;


            long[] R = new long[N - 1];
            long temp = 0;
            for (int i = N - 1; i > 1; i--)
            {
                temp += A[i];
                R[i - 1] = temp;
            }
            long ans = long.MaxValue;
            for (int i = 0; i <= N - 3; i++)
            {
                // 一番左のセグメントのイチゴの数
                l += A[i];

                // 二分探索
                int left = i + 1;
                int right = N;

                while (left < right && left <= R.Length - 1)
                {
                    // midは2,3の分割位置
                    int mid = (left + right) / 2;
                    if (mid >= R.Length)
                    {
                        mid = R.Length - 1;
                    }
                    long r = R[mid];
                    long S = total - r - l;

                    if (S < r)
                    {
                        left = mid + 1;
                    }
                    else
                    {
                        right = mid;
                    }

                    // lが最小
                    if (S > l && r > l)
                    {
                        ans = Math.Min(ans, Math.Max(r, S) - l);
                    }
                    // lが最大
                    else if (S < l && r < l)
                    {
                        ans = Math.Min(ans, l - Math.Min(r, S));
                    }
                    // それ以外
                    else
                    {
                        ans = Math.Min(ans, Math.Abs(S - r));
                    }
                }
            }

            Console.Write(ans.ToString());
        }
    }
}
