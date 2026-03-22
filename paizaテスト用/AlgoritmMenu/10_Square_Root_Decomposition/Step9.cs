using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._10_Square_Root_Decomposition
{
    class Step9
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
                    int add = line[3];

                    for (int j = X; j < Y; j++)
                    {
                        a[j] += add;
                    }

                    int bucket = X / bufferSize;
                    int bucketAnother = (Y + bufferSize - 1) / bufferSize;

                    // 同一バケット内
                    if (bucket == bucketAnother)
                    {
                        buffer[bucket] = int.MinValue;

                        int start = bucket * bufferSize;
                        int end = Math.Min(start + bufferSize, N);

                        for (int j = start; j < end; j++)
                        {
                            buffer[bucket] = Math.Max(buffer[bucket], a[j]);
                        }
                    }
                    // 更新が別バケットをまたぐ場合
                    else
                    {
                        while (bucket != bucketAnother)
                        {
                            buffer[bucket] = int.MinValue;

                            int start = bucket * bufferSize;
                            int end = Math.Min(start + bufferSize, N);

                            // end(~00)は開区間
                            for (int j = start; j < end; j++)
                            {
                                buffer[bucket] = Math.Max(buffer[bucket], a[j]);
                            }

                            bucket++;
                        }
                    }
                }
            }
        }
    }
}
