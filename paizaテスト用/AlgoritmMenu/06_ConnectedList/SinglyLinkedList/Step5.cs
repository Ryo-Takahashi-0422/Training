using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.SinglyLinkedList
{
    /// <summary>
    /// 先頭削除≒更新していく
    /// ノードを消すのではなく、next_ptr[0]が示す先頭ノードを更新していく
    /// </summary>
    class Step5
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
            int K = int.Parse(line[1]);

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

            // 先頭からノードを消していく
            for (int i = 0; i < K; i++)
            {
                // 先頭インデクスを更新
                next_ptr[0] = next_ptr[next_ptr[0]];

            }

            for (int p = next_ptr[0]; p != -1; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
