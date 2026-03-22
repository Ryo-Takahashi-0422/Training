using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Connect_2
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            long M = long.Parse(line[1]);

            List<List<int>> nodes = new List<List<int>>();
            for (long i = 0; i < N; i++)
            {
                List<int> l = new List<int>();
                nodes.Add(l);
            }

            for (long i = 0; i < M; i++)
            {
                line = Console.ReadLine().Split();
                int s = int.Parse(line[0]) - 1;
                int e = int.Parse(line[1]) - 1;

                nodes[s].Add(e);
                nodes[e].Add(s);
            }

            foreach (var node in nodes)
            {
                node.Sort();
                foreach (var s in node)
                {
                    Console.Write(s.ToString());
                }
                Console.WriteLine("");
            }
        }
    }
}
