using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.Mount_Climb
{
    /// <summary>
    /// 根付き木の頂点・辺についての情報と K 個の頂点が与えられるので、
    /// 与えられた各頂点の子の頂点番号を昇順で全て出力してください。
    /// 
    /// 入力される値
    /// N K R
    /// a_1 b_1
    /// ...
    /// a_{N-1}
    /// b_
    /// { N - 1}
    /// v_1...
    /// v_K

    /// </summary>
    class Step1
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
            int K = line[1];
            int R = line[2];

            Node[] nodes = new Node[N + 1];
            for (int i = 1; i <= N; i++)
            {
                nodes[i] = new Node();
                nodes[i].index = i;
            }

            for (int i = 0; i < N - 1; i++)
            {
                line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
                nodes[line[0]].children.Add(nodes[line[1]]);
                nodes[line[1]].parent = nodes[line[0]];
            }

            for (int i = 0; i < K; i++)
            {
                var num = int.Parse(Console.ReadLine());
                int cnt = 0;
                nodes[num].children = nodes[num].children.OrderBy(x => x.index).ToList();
                foreach (var child in nodes[num].children)
                {
                    if (cnt != nodes[num].children.Count() - 1)
                    {
                        Console.Write(child.index + " ");
                    }
                    else
                    {
                        Console.Write(child.index.ToString());
                    }
                    cnt++;
                }
                Console.WriteLine("");
            }
        }
    }
}
