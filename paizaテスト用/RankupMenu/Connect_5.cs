using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Connect_5
    {
        private class Node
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
            for (int i = 0; i < N - 1; i++)
            {
                line = Console.ReadLine().Split();
                int s = int.Parse(line[0]) - 1;
                int e = int.Parse(line[1]) - 1;

                nodes[s].nexts.Add(nodes[e]);
                nodes[e].nexts.Add(nodes[s]);
            }

            // weight
            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split();
                nodes[i].weight = int.Parse(line[0]);
            }

            Search(nodes[0], 0);

        }

        static void Search(Node curNode, int curWeight)
        {
            if (curNode.past) return;
            curWeight += curNode.weight;
            Console.WriteLine(curWeight);
            curNode.past = true;

            foreach (var node in curNode.nexts)
            {
                Search(node, curWeight);
            }

        }
    }
}
