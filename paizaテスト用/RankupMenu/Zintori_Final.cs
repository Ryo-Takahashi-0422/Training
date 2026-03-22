using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Zintori_Final
    {
        public class node
        {
            public int h;
            public int w;
            public List<node> nexts;
            public bool isPassed;
        }

        static string[,] mass;

        static void Process()
        {
            var line = Console.ReadLine().Split();
            int H = int.Parse(line[0]);
            int W = int.Parse(line[1]);

            string ini = "";
            line = Console.ReadLine().Split();
            ini = line[0];

            // マス作成
            mass = new string[H, W];
            node[,] nodes = new node[H, W];

            // 開始箇所
            int syA = 0;
            int sxA = 0;
            int syB = 0;
            int sxB = 0;

            // マスとノード作成
            for (int i = 0; i < H; i++)
            {
                var line2 = Console.ReadLine();
                for (int j = 0; j < W; j++)
                {
                    mass[i, j] = line2[j].ToString();

                    if (mass[i, j] == "A")
                    {
                        syA = i;
                        sxA = j;
                    }
                    else if (mass[i, j] == "B")
                    {
                        syB = i;
                        sxB = j;
                    }

                    // ノード作成
                    node newNode = new node();
                    newNode.h = i;
                    newNode.w = j;
                    newNode.isPassed = false;
                    newNode.nexts = new List<node>();
                    nodes[i, j] = newNode;
                }
            }

            // ノードの繋がり作成            
            for (int i = 0; i < H; i++)
            {
                for (int j = 0; j < W; j++)
                {
                    int up = i - 1;
                    int down = i + 1;
                    int left = j - 1;
                    int right = j + 1;

                    // 範囲外チェック
                    if (up >= 0)
                    {
                        nodes[i, j].nexts.Add(nodes[up, j]);
                    }
                    if (down < H)
                    {
                        nodes[i, j].nexts.Add(nodes[down, j]);
                    }
                    if (left >= 0)
                    {
                        nodes[i, j].nexts.Add(nodes[i, left]);
                    }
                    if (right < W)
                    {
                        nodes[i, j].nexts.Add(nodes[i, right]);
                    }
                }
            }

            // 実処理
            nodes[syA, sxA].isPassed = true;
            nodes[syB, sxB].isPassed = true;

            int sx = 0;
            int sy = 0;
            if (ini == "A")
            {
                CheckNextMass(nodes[syA, sxA].nexts, nodes[syB, sxB].nexts, "A", "B");
            }
            else
            {
                CheckNextMass(nodes[syB, sxB].nexts, nodes[syA, sxA].nexts, "B", "A");
            }

            int cnt = 0;
            foreach (var m in mass)
            {
                Console.Write(m);
                cnt++;
                if (cnt == W)
                {
                    Console.WriteLine("");
                    cnt = 0;
                }
            }

            int cntA = 0;
            int cntB = 0;
            foreach (var m in mass)
            {
                if (m == "A")
                {
                    cntA++;
                }
                else if (m == "B")
                {
                    cntB++;
                }
            }

            Console.WriteLine($"{cntA} {cntB}");
            if (cntA > cntB)
            {
                Console.WriteLine($"A");
            }
            else
            {
                Console.WriteLine($"B");
            }
        }

        static void CheckNextMass(List<node> nextsBefore, List<node> nextsAfter, string before, string after)
        {

            // 先行
            List<node> nextAfterNodes = new List<node>();
            string nextAfterPlayer = before;
            foreach (var nB in nextsBefore)
            {
                if (mass[nB.h, nB.w] != "#")
                {
                    if (!nB.isPassed)
                    {
                        nB.isPassed = true;

                        if (mass[nB.h, nB.w] == ".")
                        {
                            mass[nB.h, nB.w] = before;
                        }

                        for (int i = 0; i < nB.nexts.Count; i++)
                        {
                            if (mass[nB.nexts[i].h, nB.nexts[i].w] != "#")
                            {
                                if (!nB.nexts[i].isPassed && !nextAfterNodes.Contains(nB.nexts[i]))
                                {
                                    nextAfterNodes.Add(nB.nexts[i]);
                                }
                            }
                        }
                    }
                }
            }


            // 後攻
            List<node> nextBeforeNodes = new List<node>();
            string nextBeforePlayer = after;
            foreach (var nA in nextsAfter)
            {
                if (mass[nA.h, nA.w] != "#")
                {
                    if (!nA.isPassed)
                    {
                        nA.isPassed = true;

                        if (mass[nA.h, nA.w] == ".")
                        {
                            mass[nA.h, nA.w] = after;
                        }

                        for (int i = 0; i < nA.nexts.Count; i++)
                        {
                            if (mass[nA.nexts[i].h, nA.nexts[i].w] != "#")
                            {
                                if (!nA.nexts[i].isPassed && !nextBeforeNodes.Contains(nA.nexts[i]))
                                {
                                    nextBeforeNodes.Add(nA.nexts[i]);
                                }
                            }
                        }
                    }
                }
            }

            if (nextBeforeNodes.Count != 0 || nextAfterNodes.Count != 0)
            {
                CheckNextMass(nextAfterNodes, nextBeforeNodes, nextAfterPlayer, nextBeforePlayer);
            }
        }
    }
}
