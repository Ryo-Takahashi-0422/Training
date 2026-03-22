using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.MakeTriangle
{
    class Step3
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
            int K = line[1];

            Node[] nodes = new Node[N];
            for (int i = 0; i < N; i++)
            {
                nodes[i] = new Node { index = i };
            }

            for (int i = 0; i < N - 1; i++)
            {
                var pair = Console.ReadLine().Split();
                var index = int.Parse(pair[0]) - 1;
                var next = int.Parse(pair[1]) - 1;

                nodes[index].connected.Add(nodes[next]);
                nodes[next].connected.Add(nodes[index]);
            }

            for (int i = 0; i < K; i++)
            {
                var pair = Console.ReadLine().Split();
                var index = int.Parse(pair[0]) - 1;
                var next = int.Parse(pair[1]) - 1;

                if (nodes[index].connected.Select(x => x.index).Contains(next))
                {
                    Console.WriteLine("YES");
                }
                else
                {
                    Console.WriteLine("NO");
                }
            }
        }
    }
}
