using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.SinglyLinkedList
{
    /// <summary>
    /// L ~ R -1 を削除
    /// </summary>
    class Step8
    {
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
            int L = int.Parse(line[1]);
            int R = int.Parse(line[2]);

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

            // 処理不要
            if (L == R)
            {
                // 順に列挙
                for (int p = next_ptr[0]; p != -1; p = next_ptr[p])
                {
                    Console.WriteLine(value[p]);
                }
                return;
            }

            // 先頭から数えてL番目のノードからR - 1番目のノードをすべて削除
            // L前のインデックス取得
            int prev = 0;
            int preLIndex = 0;
            for (int i = 0; i < L; i++)
            {
                preLIndex = prev;
                prev = next_ptr[prev];
            }

            prev = 0;
            int preRindex = 0;
            // R - 1番目のインデクス取得
            for (int i = 0; i < R; i++)
            {
                preRindex = prev;
                prev = next_ptr[prev];
            }

            next_ptr[preLIndex] = next_ptr[preRindex];


            // 順に列挙
            for (int p = next_ptr[0]; p != -1; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
