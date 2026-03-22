using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Connect_4
    {
        private class Node
        {
            public int num;
            public List<Node> nexts;
            public bool past;
        }
        static Node[] nodes;

        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            nodes = new Node[N];

            for (int i = 0; i < N; i++)
            {
                Node node = new Node();
                node.num = i + 1;
                node.nexts = new List<Node>();
                node.past = false;
                nodes[i] = node;
            }

            for (int i = 0; i < N - 1; i++)
            {
                line = Console.ReadLine().Split();
                int s = int.Parse(line[0]) - 1;
                int e = int.Parse(line[1]) - 1;

                nodes[s].nexts.Add(nodes[e]);
                nodes[e].nexts.Add(nodes[s]);
            }

            Search(nodes[0]);

        }

        static void Search(Node curNode)
        {
            if (curNode.past) return;
            Console.WriteLine(curNode.num);
            curNode.past = true;

            foreach (var node in curNode.nexts)
            {
                Search(node);
            }

        }
    }
}
