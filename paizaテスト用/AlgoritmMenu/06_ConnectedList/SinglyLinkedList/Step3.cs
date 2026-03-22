using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.SinglyLinkedList
{
    /// <summary>
    /// 後に追加するのが先頭になるケース
    /// </summary>
    class Step3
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

            int N = int.Parse(Console.ReadLine());
            //int[] A = Console.ReadLine().Split().Select(int.Parse).ToArray();

            // 開始ノードの一つ後、つまり先頭にノードを追加していく
            for (int i = 0; i < N; i++)
            {
                // 新ノード(valueに値が入っていない最小インデックス：empty_min_idx番目のノード)に値を格納
                value[empty_min_idx] = int.Parse(Console.ReadLine());

                // 現在の先頭ノードを、新ノードの次のノードとする
                next_ptr[empty_min_idx] = next_ptr[0];

                // 新ノードを先頭とする
                next_ptr[0] = empty_min_idx;

                // valueに値が入っていない最小インデックスをインクリメントする
                empty_min_idx++;
            }

            for (int p = next_ptr[0]; p != 1023; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
