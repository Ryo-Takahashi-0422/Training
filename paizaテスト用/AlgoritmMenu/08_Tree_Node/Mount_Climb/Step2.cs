using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.Mount_Climb
{
    /// <summary>
    ///  親表示
    /// </summary>
    class Step2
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
                if (nodes[num].parent != null)
                {
                    Console.WriteLine(nodes[num].parent.index);
                }
                else
                {
                    Console.WriteLine("");
                }
            }
        }
    }
}
