using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._10_Square_Root_Decomposition
{
    /// <summary>
    /// 区間の最大値-上級 
    /// ***良問
    /// 
    /// 整数 N, K と、 長さ N の配列 A = [A_1, A_2, ..., A_N] および K 個のクエリが与えられます。
    /// 1 つのクエリにつき、整数 L, R が与えられます。
    /// 各クエリについて、配列 A の L 番目から R 番目までの要素のうち最大であるものの値を出力してください。
    /// 入力される値
    /// 入力は以下のフォーマットで与えられます。
    /// N K
    /// A_1
    /// A_2
    /// .
    /// .
    /// .
    /// A_N
    /// L_1 R_1
    /// L_2 R_2
    /// L_3 R_3
    /// .
    /// .
    /// .
    /// L_K R_K
    /// * 1 行目では、配列 A の要素数 N および、クエリの個数 K が与えられます。
    /// * 続く N 行では、配列 A の要素が先頭から順に与えられます。
    /// * 続く K 行では、クエリとして L_i, R_i がこの順に空白区切りで 1 行に 1 組与えられます。
    /// 
    /// 期待する出力
    /// 各クエリについて、配列 A の L_i 番目から R_i 番目までの要素のうち最大であるものの値を出力してください。
    /// 条件
    /// * 2 ≦ N ≦ 10000
    /// * 1 ≦ K ≦ 100000
    /// * 1 ≦ L_i ＜ R_i ≦ N
    /// * -100000 ≦ A_i ≦ 100000
    /// * 入力は合計で N + K + 1 行からなり、入力値最終行の末尾に改行が 1 つ入ります。
    /// 
    /// 入力例1
    /// 10 3
    /// 92273
    /// 38271
    /// 13195
    /// 30693
    /// 73139
    /// -48198
    /// 91078
    /// -4018
    /// -97168
    /// 89133
    /// 5 6
    /// 8 10
    /// 4 7
    /// </summary>
    class Step6
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int K = line[1];

            int[] a = new int[N];
            for (int i = 0; i < N; i++)
            {
                var l = Console.ReadLine();
                a[i] = int.Parse(l);
            }

            int bucketSize = 100;
            int bucketCount = (N + bucketSize - 1) / bucketSize;

            // (1 + 99) / 100 = 1
            // (100 + 99) / 100 = 1
            // (101 + 99) / 100 = 2
            // 切り上げしている
            int[] bucketMax = new int[bucketCount];

            // 初期値を十分小さい値で初期化
            for (int i = 0; i < bucketCount; i++)
                bucketMax[i] = int.MinValue;

            // バケット最大値の前計算
            for (int i = 0; i < N; i++)
            {
                int bucketIndex = i / bucketSize;
                bucketMax[bucketIndex] = Math.Max(bucketMax[bucketIndex], a[i]);
            }

            // クエリ処理
            for (int q = 0; q < K; q++)
            {
                var query = Console.ReadLine().Split().Select(int.Parse).ToArray();
                // L = query[0] - 1;としたのは、配列の開始が0かだから。
                // R = query[1]; としたのは、0インデクスに合わせず開区間とすることで実際の
                // インデクスR - 1までをカバーできるから

                // 0-indexに変換
                int L = query[0] - 1;
                // 半開区間[L, R)            
                int R = query[1];

                int ans = int.MinValue;

                // Lが属するバケット
                int leftBucket = L / bucketSize;
                // R - 1が属するバケット
                int rightBucket = (R - 1) / bucketSize;

                if (leftBucket == rightBucket)
                {
                    // 同じバケット内
                    for (int i = L; i < R; i++)
                        ans = Math.Max(ans, a[i]);
                }
                else
                {
                    // 左端のはみ出し
                    // Lを含むそのバケット内での最大値
                    int leftEnd = (leftBucket + 1) * bucketSize;
                    for (int i = L; i < leftEnd; i++)
                        ans = Math.Max(ans, a[i]);

                    // 完全に含まれるバケット
                    for (int b = leftBucket + 1; b < rightBucket; b++)
                        ans = Math.Max(ans, bucketMax[b]);

                    // 右端のはみ出し
                    // R- 1が属するバケットをR - 1まで
                    int rightStart = rightBucket * bucketSize;
                    for (int i = rightStart; i < R; i++)
                        ans = Math.Max(ans, a[i]);
                }

                Console.WriteLine(ans);
            }
        }
    }
}
