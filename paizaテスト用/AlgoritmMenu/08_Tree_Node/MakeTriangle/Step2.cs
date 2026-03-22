using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.MakeTriangle
{
    class Step2
    {
        class Node
        {
            public int index;
            public List<Node> connected = new List<Node>();
        }

        static void Process()
        {
            var line = Console.ReadLine();
            int N = int.Parse(line);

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

            foreach (var node in nodes)
            {
                int cnt = 0;
                node.connected.Sort((a, b) => a.index.CompareTo(b.index));
                foreach (var n in node.connected)
                {
                    if (cnt != node.connected.Count() - 1)
                    {
                        Console.Write(n.index + 1 + " ");
                    }
                    else
                    {
                        Console.Write((n.index + 1).ToString());
                    }
                    cnt++;
                }
                Console.WriteLine("");
            }
        }
    }
}
