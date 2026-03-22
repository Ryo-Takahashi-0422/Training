using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._10_Square_Root_Decomposition
{
    /// <summary>
    /// 整数 N, K と、 長さ N の配列 A = [A_1, A_2, ..., A_N] および K 個のクエリ Q が与えられます。
    /// クエリは 以下の 2 種類存在し、 1 行に 1 つ与えられます。
    /// - 0 L R: range_maxクエリ。L 項目から R 項目までの中で最も大きい要素の値を出力する。
    /// - 1 X Y: updateクエリ。X 番目の要素を Y で更新する。
    /// </summary>
    class Step8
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

            int bufferSize = 100;
            int bufferCount = (N + bufferSize - 1) / bufferSize;

            int[] buffer = new int[bufferCount];

            for (int i = 0; i < bufferCount; i++)
            {
                buffer[i] = int.MinValue;
            }

            for (int i = 0; i < N; i++)
            {
                int index = i / bufferSize;
                buffer[index] = Math.Max(buffer[index], a[i]);
            }

            // クエリ
            for (int i = 0; i < K; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();

                // 最大値出力
                if (line[0] == 0)
                {
                    // 閉
                    int left = line[1] - 1;
                    // 開
                    int right = line[2];

                    int leftBucket = left / bufferSize;
                    int rightBucket = (right - 1) / bufferSize;

                    int ans = int.MinValue;

                    if (leftBucket == rightBucket)
                    {
                        for (int j = left; j < right; j++)
                        {
                            ans = Math.Max(ans, a[j]);
                        }
                    }
                    else
                    {
                        int leftEnd = (leftBucket + 1) * bufferSize;
                        for (int j = left; j < leftEnd; j++)
                        {
                            ans = Math.Max(ans, a[j]);
                        }

                        for (int j = leftBucket + 1; j < rightBucket; j++)
                        {
                            ans = Math.Max(ans, buffer[j]);
                        }

                        int rightStart = rightBucket * bufferSize;
                        for (int j = rightStart; j < right; j++)
                        {
                            ans = Math.Max(ans, a[j]);
                        }
                    }

                    Console.WriteLine(ans.ToString());
                }

                // 更新
                else
                {
                    int X = line[1] - 1;
                    int Y = line[2];

                    a[X] = Y;

                    int bucket = X / bufferSize;

                    buffer[bucket] = int.MinValue;

                    int start = bucket * bufferSize;
                    int end = Math.Min(start + bufferSize, N);

                    for (int j = start; j < end; j++)
                    {
                        buffer[bucket] = Math.Max(buffer[bucket], a[j]);
                    }

                }
            }
        }
    }
}
