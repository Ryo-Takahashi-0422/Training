using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._11_Segment_Tree
{
    /// <summary>
    /// 配列の長さが n である配列 A が与えられます。問題 3 の手順でSegment Treeを構築し、その配列を Tree とします。
    /// Q 個のクエリが与えられるので順番に処理を行ってください。i 番目のクエリは以下の通りです。
    /// A_{p_i
    /// }
    /// を x_i に更新する。更新した後の Tree を出力する。
    /// </summary>
    class Step6
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];
            int Q = line[1];

            int bit = 1;
            int total = 0;
            int startIndex = 0;
            int preIndex = 0;
            while (true)
            {
                total += bit;
                bit <<= 1;
                startIndex = total;
                if (bit >= N)
                {
                    total += bit;
                    break;
                }

                preIndex = startIndex;
            }

            int[] ans = new int[total];
            line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int temp = startIndex;
            for (int i = 0; i < N; i++)
            {
                ans[temp] = line[i];
                temp++;
            }

            if (N == 1)
            {
                for (int i = 0; i < Q; i++)
                {
                    line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                    var index = line[0];
                    var num = line[1];

                    Console.WriteLine(num.ToString());
                }

                return;

            }


            int memStartIndex = startIndex;
            int memPreIndex = preIndex;
            for (int i = 0; i < Q; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                var index = line[0];
                var num = line[1];

                startIndex = memStartIndex;
                preIndex = memPreIndex;

                ans[startIndex + index] = num;

                int tempPreIndex = preIndex;
                // 葉より上の最大値更新
                while (preIndex != 0 || startIndex != 0)
                {
                    Recursive(tempPreIndex, ans);
                    tempPreIndex++;

                    if (tempPreIndex == startIndex)
                    {
                        preIndex >>= 1;
                        startIndex >>= 1;
                        tempPreIndex = preIndex;
                    }
                }

                int cnt = 0;
                foreach (var a in ans)
                {
                    if (cnt != ans.Length - 1)
                    {
                        Console.Write(a + " ");
                    }
                    else
                    {
                        Console.Write(a.ToString());
                    }

                    cnt++;
                }

                Console.WriteLine("");
            }
        }

        static void Recursive(int index, int[] ans)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;

            ans[index] = Math.Max(ans[left], ans[right]);
        }
    }
}
