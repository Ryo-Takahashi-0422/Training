using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.Mount_Climb
{
    /// <summary>
    /// 親要素の値が子要素よりも常に大きいか等しいヒープを最大ヒープ、
    /// 常に小さいか等しいヒープを最小ヒープといいます。
    /// この問題では最大ヒープを扱います。
    /// 根付き木の頂点の値・辺についての情報が与えられるので、
    /// この根付き木が最大ヒープであるかどうかを判定してください
    /// 
    /// ・1 行目には、根付き木の頂点の数 N, 根付き木の根の頂点の値 R が与えられます。
    /// ・続く N-1 行では、根付き木の各辺の両端の頂点の値 a_i, b_i が与えられます。
    /// ただし、a_i を値として持つ頂点が b_i を値として持つ頂点の親であることが保証されています。
    /// (1 ≦ i ≦ N-1)
    /// 入力例1
    /// 5 10
    /// 10 11
    /// 10 9
    /// 9 3
    /// 3 2
    /// </summary>
    class Step3
    {
        class Node
        {
            public int index;
            public Node parent;
            public List<Node> children = new List<Node>();
        }
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0];
            int R = line[1];

            Node[] nodes = new Node[100001];
            for (int i = 1; i < nodes.Length; i++)
            {
                nodes[i] = new Node();
                nodes[i].index = i;
            }

            bool isMaxHeap = true;
            for (int i = 0; i < N - 1; i++)
            {
                line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
                nodes[line[0]].children.Add(nodes[line[1]]);
                nodes[line[1]].parent = nodes[line[0]];

                if (nodes[line[1]].parent.index < nodes[line[1]].index)
                {
                    isMaxHeap = false;
                }
            }

            if (isMaxHeap)
            {
                Console.Write("YES");
            }
            else
            {
                Console.Write("NO");
            }

        }
    }
}
