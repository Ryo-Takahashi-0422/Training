using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.SinglyLinkedList
{
    class Step4
    {
        /// <summary>
        /// N 個の要素からなる数列 A が与えられます。
        /// A のすべての要素を順に片方向リストの末尾へ追加したのち、
        /// 末尾から連続する K 個の要素をすべて削除してください。
        /// その後、片方向リストのデータを先頭から順にすべて出力してください。
        /// 
        /// 入力される値
        /// N K
        /// A_1
        /// A_2
        /// ...
        /// A_N
        /// </summary>
        static void Process()
        {
            int[] value = new int[1024];
            value[0] = -1;
            value[1023] = -1;

            int[] next_ptr = new int[1024];
            next_ptr[0] = 1023;
            next_ptr[1023] = -1;

            // 末尾ノードのインデクス
            int back = 0;

            // valueに値が入っていない最小インデックス
            int empty_min_idx = 1;

            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int K = int.Parse(line[1]);
            //int[] A = Console.ReadLine().Split().Select(int.Parse).ToArray();

            // 末尾にノードを追加していく
            for (int i = 0; i < N; i++)
            {
                // 新ノード(valueに値が入っていない最小インデックス：empty_min_idx番目のノード)に値を格納
                value[empty_min_idx] = int.Parse(Console.ReadLine());

                next_ptr[empty_min_idx] = -1;

                // 元の末尾ノードと新ノードを連結させる
                next_ptr[back] = empty_min_idx;

                // 新ノードを末尾とする
                back = empty_min_idx;

                // valueに値が入っていない最小インデックスをインクリメントする
                empty_min_idx++;
            }

            // 末尾からノードを消していく
            for (int i = 0; i < K; i++)
            {
                // 見つけた末尾インデクスを格納
                int prev = 0;

                // 末尾を探す
                while (next_ptr[prev] != back)
                {
                    prev = next_ptr[prev];
                }

                // 末尾を消す→不要といえば不要
                next_ptr[back] = 0;
                value[back] = 0;

                // 末尾更新
                back = prev;
                next_ptr[prev] = -1;
            }

            for (int p = next_ptr[0]; p != -1; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
