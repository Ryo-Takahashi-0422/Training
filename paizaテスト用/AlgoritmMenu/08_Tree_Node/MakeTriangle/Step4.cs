using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.MakeTriangle
{
    /// <summary>
    /// 葉
    /// </summary>
    class Step4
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

            foreach (var node in nodes)
            {
                if (node.connected.Count() == 1)
                {
                    Console.WriteLine((node.index));
                }
            }
        }
    }
}
