using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._11_Segment_Tree
{
    /// <summary>
    /// 完全二分木を利用したデータ構造の構築に向けた問題
    /// 
    /// 根が頂点 X である N 頂点の完全二分木が与えられます。
    /// i (1 ≦ i ≦ N - 1) 番目の辺は親 a_i と子 b_i を結んでいます。
    /// 上記の配列で管理する方法で管理した結果(配列)を出力してください。
    /// ただし、それぞれの頂点において入力順で最初に出てきた子を左の子、
    /// 入力順で後に出てきた子を右の子としてください。
    /// 
    /// 条件
    /// すべてのテストケースについて以下の条件を満たします。
    /// 3 ≦ N ≦ 2047
    /// 0 ≦ X ≦ N - 1
    /// 0 ≦ a_i,b_i ≦ N - 1 (1 ≦ i ≦ N - 1)
    /// a_i ≠ b_i(1 ≦ i ≦ N - 1)
    /// i ≠ j なら(a_i, b_i) ≠ (a_j, b_j) かつ(a_i, b_i) ≠ (b_j, a_j)
    /// a_i(1 ≦ i ≦ N - 1) は a_i = X か a_i = b_j(j < i) のどちらかを満たす
    /// 与えられるグラフは完全二分木である
    /// </summary>
    class Step2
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
            int X = line[1];

            Node[] nodes = new Node[N];
            for (int i = 0; i < N; i++)
            {
                Node node = new Node();
                node.index = i;
                nodes[i] = node;
            }

            for (int i = 0; i < N - 1; i++)
            {
                line = Console.ReadLine().Split().Select(int.Parse).ToArray();
                var a = line[0];
                var b = line[1];

                nodes[a].nextNode.Add(b);
                nodes[b].nextNode.Add(a);
            }

            int[] ans = new int[N];
            ans[0] = X;
            nodes[X].past = true;
            Recursive(ans, 0, nodes[X], nodes);

            int c = 0;
            foreach (var n in ans)
            {
                if (c != ans.Length - 1)
                {
                    Console.Write(n + " ");
                }
                else
                {
                    Console.Write(n.ToString());
                }
                c++;
            }
        }

        static void Recursive(int[] ans, int index, Node node, Node[] _nodes)
        {
            if (node == null)
            {
                return;
            }

            int childCount = 0;

            foreach (var next in node.nextNode)
            {
                Node child = _nodes[next];

                if (!child.past)
                {
                    child.past = true;

                    // 左の子
                    if (childCount == 0)
                    {
                        ans[2 * index + 1] = child.index;
                        Recursive(ans, 2 * index + 1, child, _nodes);
                    }
                    // 右の子
                    else
                    {
                        ans[2 * index + 2] = child.index;
                        Recursive(ans, 2 * index + 2, child, _nodes);
                    }

                    childCount++;
                }
            }
        }

        // 元の再帰処理
        // 呼び出しのインデクスが共通で、上書きしてしまう。
        //static void Recursive(int[] ans, int _index, Node node, Node[] _nodes)
        //{
        //    int index = _index; int cnt = 1;
        //    int nodeCnt = 0;
        //    Node[] nextNodes = new Node[2];
        //    if (node == null)
        //    { 
        //        return; 
        //    }

        //    foreach (var n in node.nextNode) 
        //    { 
        //        if (!_nodes[n].past) 
        //        { 
        //            ans[index * 2 + cnt] = n; nextNodes[nodeCnt] = _nodes[n]; 
        //            _nodes[n].past = true; nodeCnt++; cnt++; 
        //        }
        //    }
        //    foreach (var n in nextNodes)
        //    { 
        //        index++;
        //        Recursive(ans, index, n, _nodes);
        //    }
        //}
    }
}
