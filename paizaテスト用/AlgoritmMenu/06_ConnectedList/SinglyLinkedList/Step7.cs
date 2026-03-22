using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.SinglyLinkedList
{
    /// <summary>
    /// P番目ノード削除(抜かす)
    /// </summary>
    class Step7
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
            int P = int.Parse(line[1]);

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

            // P番目ノード削除

            // 元ノードのP番目ノードの次のノード番地を得る
            int prev = 0;
            int lastIndex = 0;
            for (int i = 0; i < P; i++)
            {
                lastIndex = prev;
                prev = next_ptr[prev];
            }

            next_ptr[lastIndex] = next_ptr[prev];


            // 順に列挙
            for (int p = next_ptr[0]; p != -1; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
