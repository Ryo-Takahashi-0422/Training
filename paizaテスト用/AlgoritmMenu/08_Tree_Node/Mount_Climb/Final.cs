using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.Mount_Climb
{
    /// <summary>
    /// 山登り(final)
    /// </summary>
    class Final
    {
        public class Node
        {
            public int id;
            public bool past;
            public List<int> to = new List<int>();
            public int parent;
            public List<int> children = new List<int>();
            public int depth;
        }

        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0]; // 山のチェックポイントの数
            int T = line[1]; // 山の頂点に割り当てられたチェックポイントの番号 = Root
            int S = line[2]; // paiza 君が出発したチェックポイントの番号
            int C = line[3]; // paiza 君が山を登った回数
            int D = line[4]; // paiza 君が山を降りた回数

            Node[] nodes = new Node[N + 1];
            for (int i = 1; i < N + 1; i++)
            {
                Node node = new Node();
                node.id = i;
                node.past = false;
                node.parent = -1;
                node.depth = 0;
                nodes[i] = node;
            }

            // 山の N-1 本の道の両端のチェックポイントの番号
            for (int i = 0; i < N - 1; i++)
            {
                line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
                var a = line[0];
                var b = line[1];

                nodes[a].to.Add(b);
                nodes[b].to.Add(a);
            }

            Queue<int> q = new Queue<int>();
            nodes[T].depth = 0;
            nodes[T].past = true;
            q.Enqueue(T);
            // 地図作成
            while (q.Count > 0)
            {
                var s = q.Dequeue();
                var nexts = nodes[s].to;
                foreach (var n in nexts)
                {
                    if (!nodes[n].past)
                    {
                        nodes[n].parent = s;
                        nodes[n].past = true;
                        nodes[n].depth = nodes[s].depth + 1;
                        nodes[s].children.Add(n);
                        q.Enqueue(n);
                    }
                }
            }

            // スタート地点からC回上る・D回下ることで到達できるポイントを探索する
            // 上る：親へ、下る：子へ　移動する
            // 到達できるポイントの子のパターンが応え
            int startDepth = nodes[S].depth;
            List<int> reachList = new List<int>();

            if (C >= startDepth)
            {
                int down = D - (C - startDepth);

                foreach (var node in nodes)
                {
                    if (node == null) continue;
                    if (node.depth == down) reachList.Add(node.id);
                }
            }
            else
            {
                Node node = nodes[S];
                for (int i = 0; i < C; i++)
                {
                    node = nodes[node.parent];
                }

                if (D == 0)
                {
                    reachList.Add(node.id);
                }
                else
                {
                    // C 回上った後の node が今の位置（起点）
                    List<int> cur = new List<int>();
                    cur.Add(node.id);

                    for (int step = 0; step < D; step++)
                    {
                        List<int> next = new List<int>();

                        foreach (var u in cur)
                        {
                            foreach (var v in nodes[u].children)
                            {
                                next.Add(v);
                            }
                        }

                        cur = next;
                    }

                    // cur が D 回下った後に到達可能な全ノード
                    reachList = cur;
                }
            }

            reachList.Sort();
            foreach (var j in reachList)
            {
                Console.WriteLine(j);
            }
        }
    }
}
