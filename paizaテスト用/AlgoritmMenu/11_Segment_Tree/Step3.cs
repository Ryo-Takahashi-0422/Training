using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._11_Segment_Tree
{
    /// <summary>
    /// では、以下の問題ではこの方法でSegment Treeを構築してみましょう。
    /// (問題)
    /// 長さ n の配列 A が与えられます。上記の方法で求まる Tree を出力してください。ただし、ダミーのデータは 0 としてください。
    /// </summary>
    class Step3
    {
        class Node
        {
            public bool past;
            public int index;
            public List<int> nextNode = new List<int>();
        }
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];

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
                Console.WriteLine("1");
                Console.WriteLine(ans[1].ToString());
                return;
            }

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

            Console.WriteLine(ans.Length);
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
        }

        static void Recursive(int index, int[] ans)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;

            ans[index] = Math.Max(ans[left], ans[right]);
        }
    }
}
