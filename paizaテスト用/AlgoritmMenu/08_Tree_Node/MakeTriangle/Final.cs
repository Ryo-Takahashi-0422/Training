using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._08_Tree_Node.MakeTriangle
{
    /// <summary>
    /// paiza 君と erik 君は、1 〜 N 番の頂点からなる、任意の連続する 
    /// 3 頂点が一直線上に並んでいない木が書かれた紙を使って、次のような遊びを思いつきました。
    /// 木の中で連続して繋がっている 3 つの頂点の端の 2 つの頂点を結び、
    /// 元々木に含まれる 2 辺と合わせて三角形を作る。
    /// 交互に三角形を作っていき、先に三角形を作れなくなった方の負け！
    /// 2 人は paiza 君が先攻、 erik 君が後攻でこのゲームを遊ぶことにしました。
    /// 用意した木についての情報が与えられるので、両者が最適な戦略を取ったとき
    /// どちらが勝利するかを判定してください。
    /// 例として、入力例 1 の表す以下の木でゲームを行った場合、paiza 君と erik 君
    /// は赤い線と青い線を引いていき、先に線が引けなくなるのは erik 君なので、勝者は paiza 君となります。
    /// 
    /// N
    /// a_1 b_1
    /// ...
    /// a_{N-1}
    /// b_
    /// { N - 1}
    /// ・1 行目には、頂点の数 N が与えられます。
    /// ・続く N-1 行では、各辺の両端の頂点 a_i , b_i が与えられます。(1 ≦ i ≦ N-1)
    /// 
    /// 期待する出力
    /// ・勝者の名前(paiza or erik) を 1 行で出力してください。
    /// 
    /// 条件
    /// すべてのテストケースにおいて、以下の条件をみたします。
    /// ・ 1 ≦ N ≦ 100
    /// ・ 1 ≦ a_i , b_i ≦ N(1 ≦ i<N)
    /// 
    /// 入力例1
    /// 7
    /// 1 3
    /// 1 5
    /// 2 3
    /// 4 3
    /// 6 5
    /// 7 1
    /// 
    /// 三角形を作るのに必要なのは、ある頂点の次数(接続する頂点の数)をdegとしたとき、
    /// 以下式よりその頂点から作れる三角形の数を計算し、総計を奇遇で判定すればよい。
    /// なお、式の意味としては頂点を2点選べば三角形が作れる。⇒deg C 2
    /// 結果として、/2することで選択順序の異なる同一選択肢を消去している。
    /// deg C 2 
    /// ⇒ deg! / (deg - 2)! * 2!
    /// ⇒ deg * (deg - 1) / 2!
    /// ⇒ deg * (deg - 1) / 2
    /// </summary>
    class Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int N = line[0];
            int[] deg = new int[N + 1];
            int triangle = 0;

            for (int i = 0; i < N - 1; i++)
            {
                var l = Console.ReadLine().Split();
                deg[int.Parse(l[0])]++;
                deg[int.Parse(l[1])]++;
            }

            for (int i = 1; i <= N; i++)
            {
                triangle += deg[i] * (deg[i] - 1) / 2;
            }

            if (triangle % 2 == 0)
            {
                Console.Write("erik");
            }
            else
            {
                Console.Write("paiza");
            }

        }

        // 元はこれ
        // 解けてはいるが、処理速度は最悪ケースである
        //class Node
        //{
        //    public int index;
        //    public List<Node> connected = new List<Node>();
        //}

        //static List<Node[]> triangle;

        //static void Process()
        //{
        //    var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
        //    int N = line[0];

        //    if (N < 3)
        //    {
        //        Console.Write("erik");
        //        return;
        //    }

        //    triangle = new List<Node[]>();

        //    Node[] nodes = new Node[N];
        //    for (int i = 0; i < N; i++)
        //    {
        //        nodes[i] = new Node { index = i + 1};
        //    }

        //    for (int i = 0; i < N - 1; i++)
        //    {
        //        var pair = Console.ReadLine().Split();
        //        var index = int.Parse(pair[0]) - 1;
        //        var next = int.Parse(pair[1]) - 1;

        //        nodes[index].connected.Add(nodes[next]);
        //        nodes[next].connected.Add(nodes[index]);
        //    }

        //    foreach (var node in nodes)
        //    {
        //        int[] past = new int[3];
        //        Node[] pastNode = new Node[3];
        //        Search(node, 0, past, pastNode);
        //    }

        //    if (triangle.Count() % 2 == 0)
        //    {
        //        Console.Write("erik");
        //    }
        //    else
        //    {
        //        Console.Write("paiza");
        //    }
        //}

        //static void Search(Node node, int _depth, int[] past, Node[] pastNode)
        //{
        //    int depth = _depth;
        //    past[depth] = node.index;
        //    pastNode[depth] = node;
        //    depth++;

        //    if (depth == 3)
        //    {
        //        pastNode = pastNode.OrderBy(x => x.index).ToArray();
        //        bool allSame = false;
        //        bool isSame0 = false;
        //        bool isSame1 = false;
        //        bool isSame2 = false;

        //        foreach (var n in triangle)
        //        {
        //            isSame0 = n[0].index == pastNode[0].index;
        //            isSame1 = n[1].index == pastNode[1].index;
        //            isSame2 = n[2].index == pastNode[2].index;
        //            if (isSame0 && isSame1 && isSame2)
        //            {
        //                allSame = true;
        //                break;
        //            }
        //        }

        //        if (!allSame)
        //        {
        //            triangle.Add(pastNode);
        //        }
        //        return;
        //    }

        //    foreach (var n in node.connected)
        //    {
        //        if (!past.Contains(n.index)) 
        //        {
        //            Search(n, depth, past, pastNode);
        //        }
        //    }
        //}
    }
}
