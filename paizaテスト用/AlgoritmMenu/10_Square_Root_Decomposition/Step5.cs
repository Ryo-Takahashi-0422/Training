using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._10_Square_Root_Decomposition
{
    /// <summary>
    /// 整数 N, D, K と、 長さ N の配列 A = [A_1, A_2, ..., A_N] および K 個のクエリが与えられます。
    /// 1 つのクエリにつき、整数 L, R が与えられます。
    /// 各クエリについて、配列 A の L 番目から R 番目までの要素のうち最大であるものの値を出力してください。
    /// ただし、N = D* D であることが保証されます。
    /// また、R は常に D の倍数であることが、L は { D の倍数 + 1}
    /// であることが保証されます。
    /// </summary>
    class Step5
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int D = line[1];
            int K = line[2];

            int[] a = new int[N];
            int[] d = new int[D];
            int index = 0;
            int cnt = 0;
            int max = int.MinValue;
            for (int i = 0; i < N; i++)
            {
                var l = int.Parse(Console.ReadLine());
                a[i] = l;

                max = Math.Max(max, a[i]);
                cnt++;
                if (cnt == D)
                {
                    cnt = 0;
                    d[index] = max;
                    index++;
                    max = int.MinValue;
                }
            }

            for (int i = 0; i < K; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                int s = line[0];
                int e = line[1];
                int startBlock = (s - 1) / D;
                int endBlock = (e - 1) / D;

                int ans = int.MinValue;
                for (int b = startBlock; b <= endBlock; b++)
                {
                    ans = Math.Max(ans, d[b]);
                }

                Console.WriteLine(ans);
            }
        }
    }
}
