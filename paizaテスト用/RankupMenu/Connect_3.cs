using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    // TODO もっとスマートに
    class Connect_3
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            long M = long.Parse(line[1]);

            List<List<string>> nodes = new List<List<string>>();
            List<List<string>> weights = new List<List<string>>();
            for (int i = 0; i < N; i++)
            {
                List<string> l = new List<string>();
                nodes.Add(l);
                string n = "";
                for (int j = 0; j < N; j++)
                {
                    nodes[i].Add("0");
                }


                List<string> w = new List<string>();
                weights.Add(w);
            }

            for (long i = 0; i < M; i++)
            {
                line = Console.ReadLine().Split();
                int s = int.Parse(line[0]) - 1;
                int e = int.Parse(line[1]) - 1;
                string weight = line[2];

                nodes[s][e] = weight;

                weights[s].Add($"{e}" + "(" + $"{weight}" + ")");
            }

            foreach (var node in nodes)
            {
                foreach (var n in node)
                {
                    Console.Write(n);
                }
                Console.WriteLine("");
            }

            foreach (var w in weights)
            {
                // オーダー
                if (w.Count > 1)
                {
                    var sorted = w
                                .OrderBy(x => int.Parse(x.Substring(0, x.IndexOf('('))))
                                .ToList();
                    foreach (var s in sorted)
                    {
                        Console.Write(s.ToString());
                    }
                    if (w != weights[weights.Count - 1])
                        Console.WriteLine("");
                }

                else
                {
                    for (int i = 0; i < w.Count; i++)
                    {
                        Console.Write(w[i].ToString());
                    }
                    if (w != weights[weights.Count - 1])
                        Console.WriteLine("");
                }
            }
        }
    }
}
