using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._11_Segment_Tree
{
    class Step1
    {
        class Node
        {
            public int index;
            public List<int>nextNode = new List<int>();
        }
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];

            Node[] nodes = new Node[N];
            for (int i = 0; i < N; i++)
            {
                Node node = new Node();
                node.index = i + 1;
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

            for (int i = 0; i < N; i++)
            {
                nodes[i].nextNode.Sort();
            }

            foreach (var node in nodes)
            {
                var nexts = node.nextNode;
                foreach (var n in nexts)
                {
                    if (n != nexts.Last())
                        Console.Write(n + " ");
                    else
                        Console.Write(n.ToString());
                }
                Console.WriteLine("");
            }
        }
    }
}
