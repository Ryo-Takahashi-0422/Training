using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用
{
    class A093
    {
        /// <summary>
        /// 解けた。が、chatgpt的には80点。最適ではなく、過剰アルゴリズム
        /// </summary>
        class Node
        {
            public int H;
            public int W;
            public List<Node> nexts;
            public long coin;
        }
        static long maxValue;

        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            var H = line[0];
            var W = line[1];
            var K = line[2];
            maxValue = 0;

            List<Node> nodes = new List<Node>();
            for (int i = 0; i < H; i++)
            {
                var line2 = Console.ReadLine().Split().Select(x => long.Parse(x)).ToArray();

                for (int j = 0; j < W; j++)
                {
                    Node node = new Node();
                    node.H = i;
                    node.W = j;
                    node.coin = line2[j];
                    node.nexts = new List<Node>();
                    nodes.Add(node);
                }
            }

            if (H == 1 && W == 1 && K == 1)
            {
                Console.Write(nodes[0].coin.ToString());
                return;
            }

            for (int i = 0; i < H; i++)
            {
                for (int j = 0; j < W; j++)
                {
                    // 上端
                    if (i == 0 && H > 1)
                    {
                        nodes[i * W + j].nexts.Add(nodes[(i + 1) * W + j]);
                    }
                    // 下端
                    else if (i == H - 1 && H > 1)
                    {
                        nodes[i * W + j].nexts.Add(nodes[(i - 1) * W + j]);
                    }
                    else
                    {
                        if (H > 1)
                        {
                            nodes[i * W + j].nexts.Add(nodes[(i + 1) * W + j]);
                            nodes[i * W + j].nexts.Add(nodes[(i - 1) * W + j]);
                        }
                    }

                    // 左端
                    if (j == 0 && W > 1)
                    {
                        nodes[i * W + j].nexts.Add(nodes[i * W + j + 1]);
                    }
                    // 右端
                    else if (j == W - 1 && W > 1)
                    {
                        nodes[i * W + j].nexts.Add(nodes[i * W + j - 1]);
                    }
                    else
                    {
                        if (W > 1)
                        {
                            nodes[i * W + j].nexts.Add(nodes[i * W + j + 1]);
                            nodes[i * W + j].nexts.Add(nodes[i * W + j - 1]);
                        }
                    }
                }
            }

            // 探索
            long value = 0;
            for (int i = 0; i < H; i++)
            {
                for (int j = 0; j < W; j++)
                {
                    int[,] hwList = new int[K + 1, 2];

                    Searching(nodes[i * W + j], value, hwList, 0, K);
                }
            }

            Console.Write(maxValue.ToString());
        }

        static void Searching(Node curNode, long value, int[,] hwList, int depth, int K)
        {
            if (depth > K)
            {
                return;
            }

            hwList[depth, 0] = curNode.H;
            hwList[depth, 1] = curNode.W;
            value += curNode.coin;
            if (depth == K)
            {
                maxValue = Math.Max(maxValue, value);
                return;
            }


            foreach (var node in curNode.nexts)
            {
                bool canGo = true;
                for (int i = 0; i < K + 1; i++)
                {
                    if (hwList[i, 0] == node.H && hwList[i, 1] == node.W)
                    {
                        canGo = false;
                    }
                }

                if (canGo)
                {
                    Searching(node, value, hwList, depth + 1, K);
                }
            }
        }



        // 2025/12/7
        // Tupleはそもそもpaizaで使えない。
        // 0点だった...

        //static int H, W, K;
        //static int[,] grid = { };
        //static bool[,] isVisited;

        //static int[] dx = { 1, -1, 0, 0 };
        //static int[] dy = { 0, 0, 1, -1 };

        //static int initNum = -1;

        //static int ans = 0;

        //struct nodes
        //{
        //    public List<List<Tuple<int, int>>> routes;
        //}
        //static nodes tempNodes;

        //static void Process()
        //{
        //    long ans = 0;

        //    var first = Console.ReadLine().Split();
        //    H = int.Parse(first[0]); // 縦
        //    W = int.Parse(first[1]); // 横
        //    K = int.Parse(first[2]); // 移動回数

        //    grid = new int[H, W];
        //    isVisited = new bool[H, W];
        //    int col = 0;

        //    for (int i = 0; i < H; i++)
        //    {
        //        var nums = Console.ReadLine().Split();
        //        foreach (var num in nums)
        //        {
        //            grid[i, col] = int.Parse(num);
        //            col++;
        //            if (col == W)
        //            {
        //                col = 0;
        //            }
        //        }
        //    }

        //    for (int y = 0; y < H; y++)
        //    {
        //        for (int x = 0; x < W; x++)
        //        {
        //            isVisited[y, x] = true;

        //            List<Tuple<int, int>> newRoute = new List<Tuple<int, int>>();
        //            newRoute.Add(Tuple.Create(y, x));
        //            tempNodes.routes.Add(newRoute);

        //            // 全初期位置から探索
        //            Explore(x, y, 0, grid[y, x]);

        //            // isVisit初期化
        //            for (int i = 0; i < H; i++)
        //            {
        //                for (int j = 0; j < W; j++)
        //                {
        //                    isVisited[i, j] = false;
        //                }
        //            }

        //        }

        //    }

        //    Console.WriteLine(ans.ToString());
        //}

        //static void Explore(int x, int y, int step, int sum)
        //{
        //    if (step == K)
        //    {
        //        ans = Math.Max(ans, sum);
        //        return;
        //    }

        //    for (int dir = 0; dir < 4; dir++)
        //    {
        //        int ny = y + dy[dir];
        //        int nx = x + dx[dir];

        //        if (0 <= ny && ny < H &&
        //           0 <= nx && nx < W)
        //        {
        //            if (isVisited[ny, nx])
        //            {
        //                isVisited[ny, nx] = true;
        //                Explore(nx, ny, step + 1, sum + grid[ny, nx]);
        //                isVisited[ny, nx] = false;
        //            }
        //        }
        //    }
        //}
    }
}
