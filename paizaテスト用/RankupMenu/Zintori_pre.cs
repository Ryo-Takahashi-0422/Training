using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class Zintori_pre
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
            int N = int.Parse(line[2]);

            // マス作成
            mass = new string[H, W];
            node[,] nodes = new node[H, W];

            // 開始箇所
            int sy = 0;
            int sx = 0;

            // マスとノード作成
            for (int i = 0; i < H; i++)
            {
                line = Console.ReadLine().Split();
                for (int j = 0; j < W; j++)
                {
                    mass[i, j] = line[0][j].ToString();

                    if (mass[i, j] == "*")
                    {
                        sy = i;
                        sx = j;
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

            int[] numbers = new int[N];
            // 数取得
            for (int i = 0; i < N; i++)
            {
                line = Console.ReadLine().Split();
                numbers[i] = int.Parse(line[0]);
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
            int weight = 0;
            mass[sy, sx] = weight.ToString();
            weight++;
            int startWeight = weight;
            nodes[sy, sx].isPassed = true;
            foreach (var next in nodes[sy, sx].nexts)
            {
                if (mass[next.h, next.w] != "#")
                {
                    CheckNextMass(next, startWeight);
                }
            }

            // ?

            int cnt = 0;
            foreach (var m in mass)
            {
                if (m == "#" || m == ".")
                {
                    Console.Write(m);
                }
                else if (numbers.Contains(int.Parse(m)))
                {
                    Console.Write("?");
                }
                else if (int.TryParse(m, out int r))
                {
                    Console.Write("*");
                }

                cnt++;
                if (cnt == W)
                {
                    Console.WriteLine("");
                    cnt = 0;
                }
            }
        }

        static void CheckNextMass(node n, int weight)
        {
            if (!n.isPassed)
            {
                n.isPassed = true;

                if (mass[n.h, n.w] == "." ||
                    int.Parse(mass[n.h, n.w]) > weight)
                {
                    mass[n.h, n.w] = weight.ToString();
                }
                weight++;
                foreach (var next in n.nexts)
                {
                    if (mass[next.h, next.w] != "#")
                    {
                        CheckNextMass(next, weight);
                    }
                }
            }
            else if (int.Parse(mass[n.h, n.w]) > weight)
            {
                mass[n.h, n.w] = weight.ToString();
                weight++;
                foreach (var next in n.nexts)
                {
                    if (mass[next.h, next.w] != "#")
                    {
                        CheckNextMass(next, weight);
                    }
                }
            }
        }
    }
}
