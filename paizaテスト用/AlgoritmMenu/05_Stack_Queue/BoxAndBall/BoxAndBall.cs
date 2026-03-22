using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._05_Stack_Queue.BoxAndBall
{
    class BoxAndBall
    {
        /// <summary>
        /// 幅 1 の筒状の箱に数値の書かれた直径 1 のボールを入れます。
        /// 各ボールは同じ数値のボールが隣合ったときに結合し、数値が 2 倍になります。
        /// それぞれ A_i と書かれた N 個のボールがあり、順番に箱の底へ入れていきます。
        /// 最終的な箱の中のようすを、箱の天井から順に出力してください。
        /// 
        /// 入力される値
        /// N
        /// A_0 A_1...A_N
        /// 
        /// 期待する出力
        /// 最終的な箱の中のようすを、箱の天井から順に出力してください。
        /// 末尾には改行を入れ、余計な文字、空行を含んではいけません
        /// 
        /// 条件
        /// すべてのテストケースにおいて、以下の条件をみたします。
        /// N は 1 以上 50,000 未満
        /// 0 ≦ A_i< 50,000
        /// 
        /// 入力例1
        /// 6
        /// 3 2 5 5 4 3
        /// </summary>
        static void Process()
        {
            // GPTの超スリム&効率的コード
            int N = int.Parse(Console.ReadLine());
            int[] A = Console.ReadLine().Split().Select(int.Parse).ToArray();

            Stack<int> stack = new Stack<int>();

            foreach (int x in A)
            {
                int a = x;

                // 上と同じなら結合を繰り返す
                while (stack.Count > 0 && stack.Peek() == a)
                {
                    stack.Pop();
                    a *= 2;
                }

                stack.Push(a);
            }

            // 天井（スタックの上）から出力
            while (stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }

            // 自分の通過コード
            //var line = Console.ReadLine().Split();
            //int N = int.Parse(line[0]);
            //Stack<int> s = new Stack<int>();

            //bool isSame = false;
            //line = Console.ReadLine().Split();
            //s.Push(int.Parse(line[0]));
            //for (int i = 1; i < N; i++)
            //{
            //    while (true)
            //    {
            //        if (!isSame)
            //        {
            //            int pre = s.Pop();
            //            int cur = int.Parse(line[i]);
            //            if (pre == cur)
            //            {
            //                isSame = true;
            //                cur = pre + cur;
            //                s.Push(cur);

            //                if (s.Count == 1)
            //                {
            //                    isSame = false;
            //                    break;
            //                }
            //            }
            //            else
            //            {
            //                s.Push(pre);
            //                s.Push(cur);
            //                break;
            //            }
            //        }
            //        // 同じの発生かつスタックに2つ以上
            //        else
            //        {
            //            int cur = s.Pop();
            //            int pre = s.Pop();

            //            if (cur != pre)
            //            {
            //                s.Push(pre);
            //                s.Push(cur);
            //                isSame = false;
            //                break;
            //            }
            //            else
            //            {
            //                cur = pre + cur;
            //                s.Push(cur);
            //            }

            //            if (s.Count() == 1)
            //            {
            //                isSame = false;
            //                break;
            //            }
            //        }


            //    }
            //}

            //while (s.Count > 0)
            //{
            //    Console.WriteLine(s.Pop());
            //}
        }
    }
}
