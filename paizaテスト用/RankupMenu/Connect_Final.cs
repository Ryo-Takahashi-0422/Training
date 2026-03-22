using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Connect_Final
    {        private class Node
        {
            public int num;
            public int weight;
            public List<Node> nexts;
            public bool past;
        }
        static Node[] nodes;

        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            long M = long.Parse(line[1]);
            nodes = new Node[N];

            // node
            for (int i = 0; i < N; i++)
            {
                Node node = new Node();
                node.num = i + 1;
                node.nexts = new List<Node>();
                node.past = false;
                nodes[i] = node;
            }

            // nexts
            for (int i = 0; i < M; i++)
            {
                line = Console.ReadLine().Split();
                int s = int.Parse(line[0]) - 1;
                int e = int.Parse(line[1]) - 1;

                nodes[s].nexts.Add(nodes[e]);
                nodes[e].nexts.Add(nodes[s]);
            }

            Search(nodes[0]);

            foreach (var node in nodes)
            {
                if (!node.past)
                {
                    Console.Write("NO");
                    return;
                }
            }

            Console.Write("YES");
        }

        static void Search(Node curNode)
        {
            if (curNode.past) return;
            curNode.past = true;

            foreach (var node in curNode.nexts)
            {
                Search(node);
            }

        }
    }
}
