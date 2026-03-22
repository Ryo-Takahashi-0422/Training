using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.Mount_Climb
{
    class Step4
    {
        struct Edge
        {
            public int to;
            public int id;
            public Edge(int t, int i)
            {
                to = t;
                id = i;
            }
        }
        static void Process()
        {
            var t = Console.ReadLine().Split();
            int N = int.Parse(t[0]);
            int R = int.Parse(t[1]);

            // 入力順の辺
            int[] U = new int[N - 1];
            int[] V = new int[N - 1];

            // 隣接リスト
            List<Edge>[] g = new List<Edge>[N + 1];
            for (int i = 1; i <= N; i++)
            {
                g[i] = new List<Edge>();
            }

            for (int i = 0; i < N - 1; i++)
            {
                var s = Console.ReadLine().Split();
                U[i] = int.Parse(s[0]);
                V[i] = int.Parse(s[1]);

                g[U[i]].Add(new Edge(V[i], i));
                g[V[i]].Add(new Edge(U[i], i));
            }

            // parent[v] = v の親 (rootは0)
            int[] parent = new int[N + 1];
            for (int i = 1; i <= N; i++) parent[i] = -1;

            // BFS
            Queue<int> q = new Queue<int>();
            parent[R] = 0;
            q.Enqueue(R);

            while (q.Count > 0)
            {
                int v = q.Dequeue();
                foreach (var e in g[v])
                {
                    if (parent[e.to] == -1)
                    {
                        parent[e.to] = v;
                        q.Enqueue(e.to);
                    }
                }
            }

            // 入力順で親子関係を判定
            for (int i = 0; i < N - 1; i++)
            {
                if (parent[V[i]] == U[i])
                    Console.WriteLine("A"); // U[i] -> V[i]
                else
                    Console.WriteLine("B"); // V[i] -> U[i]
            }
        }


        // 以下は自分の
        // paizaはTuple使えない
        //class Node
        //{
        //    public int index;
        //    public int layer;
        //}

        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
        //    int N = line[0];
        //    int R = line[1];

        //    List<Tuple<int, int>> pair = new List<Tuple<int, int>>();
        //    List<Tuple<int, int>> pair2 = new List<Tuple<int, int>>();
        //    for (int i = 0; i < N - 1; i++)
        //    {
        //        line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
        //        pair.Add(Tuple.Create(line[0], line[1]));
        //        pair2.Add(Tuple.Create(line[0], line[1]));
        //    }

        //    Node[] nodes = new Node[N + 1];
        //    for (int i = 1; i <= N; i++)
        //    {
        //        Node node = new Node();
        //        nodes[i] = node;
        //        nodes[i].index = i;
        //        nodes[i].layer = int.MaxValue;
        //    }

        //    int layer = 0;
        //    nodes[R].layer = layer;


        //    bool isEnd = false;
        //    while (!isEnd)
        //    {
        //        var array = nodes.Where(x => x != null).Where(x => x.layer == layer).ToArray();
        //        layer++;
        //        foreach (var a in array)
        //        {
        //            var p1 = pair.Where(x => x.Item1 == a.index).ToArray();
        //            foreach (var p in p1)
        //            {
        //                nodes[p.Item2].index = p.Item2;
        //                nodes[p.Item2].layer = layer;

        //                pair.Remove(p);
        //            }

        //            var p2 = pair.Where(x => x.Item2 == a.index).ToArray();
        //            foreach (var p in p2)
        //            {
        //                nodes[p.Item1].index = p.Item1;
        //                nodes[p.Item1].layer = layer;

        //                pair.Remove(p);
        //            }
        //        }

        //        if (array.Length == 0)
        //        {
        //            isEnd = true;
        //        }
        //    }

        //    foreach (var p in pair2)
        //    {
        //        if (nodes[p.Item1].layer < nodes[p.Item2].layer)
        //        {
        //            Console.WriteLine("A");
        //        }
        //        else
        //        {
        //            Console.WriteLine("B");
        //        }
        //    }
        //}
    }
}
