using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._10_Square_Root_Decomposition
{
    /// <summary>
    /// 最小値版
    /// </summary>
    class Step7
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
                buffer[i] = int.MaxValue;
            }

            for (int i = 0; i < N; i++)
            {
                int index = i / bufferSize;
                buffer[index] = Math.Min(buffer[index], a[i]);
            }

            // クエリ
            for (int i = 0; i < K; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                // 閉
                int left = line[0] - 1;
                // 開
                int right = line[1];

                int leftBucket = left / bufferSize;
                int rightBucket = (right - 1) / bufferSize;

                int ans = int.MaxValue;

                if (leftBucket == rightBucket)
                {
                    for (int j = left; j < right; j++)
                    {
                        ans = Math.Min(ans, a[j]);
                    }
                }
                else
                {
                    int leftEnd = (leftBucket + 1) * bufferSize;
                    for (int j = left; j < leftEnd; j++)
                    {
                        ans = Math.Min(ans, a[j]);
                    }

                    for (int j = leftBucket + 1; j < rightBucket; j++)
                    {
                        ans = Math.Min(ans, buffer[j]);
                    }

                    int rightStart = rightBucket * bufferSize;
                    for (int j = rightStart; j < right; j++)
                    {
                        ans = Math.Min(ans, a[j]);
                    }
                }

                Console.WriteLine(ans.ToString());
            }
        }
    }
}
