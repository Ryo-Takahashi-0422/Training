using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Connect_1
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            long M = long.Parse(line[1]);

            List<string> nodes = new List<string>();
            for (long i = 0; i < N; i++)
            {
                string n = "";
                for (long j = 0; j < N; j++)
                {
                    n += "0";
                }
                nodes.Add(n);
            }

            for (long i = 0; i < M; i++)
            {
                line = Console.ReadLine().Split();
                int s = int.Parse(line[0]) - 1;
                int e = int.Parse(line[1]) - 1;

                char[] sNodeArray = nodes[s].ToCharArray();
                sNodeArray[e] = '1';
                nodes[s] = new string(sNodeArray);

                char[] eNodeArray = nodes[e].ToCharArray();
                eNodeArray[s] = '1';
                nodes[e] = new string(eNodeArray);
            }

            foreach (var node in nodes)
            {
                Console.WriteLine(node);
            }
        }
    }
}
