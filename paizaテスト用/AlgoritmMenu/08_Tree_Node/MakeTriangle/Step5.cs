using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.MakeTriangle
{
    /// <summary>
    /// ノードの葉を削っていく。
    /// 1,2つ残る中心ノードを抽出する問題。
    /// これでも解けるが、最適解ではない。
    /// つまり、接続ノードの情報のみではなく、接続数をカウントしておき
    /// 葉を削る→接続数を減らす。
    /// さらに、1枚→キューに入れて一度だけ処理するとするとより管理しやすい。
    /// </summary>
    class Step5
    {
        class Node
        {
            public int index;
            public List<Node> connected = new List<Node>();
        }

        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0];

            Node[] nodes = new Node[N];
            for (int i = 0; i < N; i++)
            {
                nodes[i] = new Node { index = i + 1 };
            }

            for (int i = 0; i < N - 1; i++)
            {
                var pair = Console.ReadLine().Split();
                var index = int.Parse(pair[0]) - 1;
                var next = int.Parse(pair[1]) - 1;

                nodes[index].connected.Add(nodes[next]);
                nodes[next].connected.Add(nodes[index]);
            }

            while (nodes.Count() > 2)
            {
                var connectedOne = nodes.Where(x => x.connected.Count == 1).ToArray();
                foreach (var node in connectedOne)
                {
                    foreach (var n in nodes)
                    {
                        n.connected.Remove(node);
                    }
                    nodes = nodes.Where(x => x.index != node.index).ToArray();
                }
            }

            nodes = nodes.OrderBy(x => x.index).ToArray();

            foreach (var node in nodes)
            {
                Console.WriteLine(node.index.ToString());
            }
        }
    }
}
