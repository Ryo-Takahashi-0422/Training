using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._11_Segment_Tree
{
    /// <summary>
    /// Q 個のクエリが与えられるので順番に処理を行ってください。i 番目のクエリは以下の通りです。
    /// 配列の長さが 2 ^ k_i である配列 A に対し、問題 3 の手順でSegment Treeを構築した。A_{p_i}
    /// から A_ { p_i + 2 ^ l_i - 1}までの計算結果が入っている頂点番号を出力する。
    /// </summary>
    class Step7
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long Q = line[0];

            for (long i = 0; i < Q; i++)
            {
                line = Console.ReadLine().Split().Select(long.Parse).ToArray();
                long k = line[0];
                long p = line[1];
                long l = line[2];

                long _k = k - l;

                long result = (1L << (int)_k) - 1 + p / (1L << (int)l);
                Console.WriteLine(result);
            }
        }
    }
}
