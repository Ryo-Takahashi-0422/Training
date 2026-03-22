using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.DoublyLinkedList
{
    /// <summary>
    /// P番目消し
    /// </summary>
    class Step6
    {
        static void Process()
        {
            int[] value = new int[1024];
            value[0] = -1;
            value[1023] = -1;

            int[] next_ptr = new int[1024];
            next_ptr[0] = 1023;
            next_ptr[1023] = -1;

            int[] prev_ptr = new int[1024];
            prev_ptr[0] = -1;
            prev_ptr[1023] = 0;

            // valueに値が入っていない最小インデックス
            int empty_min_idx = 1;

            int back = 0;

            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int P = int.Parse(line[1]);

            // 末尾に追加していく
            for (int i = 0; i < N; i++)
            {
                value[empty_min_idx] = int.Parse(Console.ReadLine());

                next_ptr[empty_min_idx] = next_ptr[back];
                prev_ptr[empty_min_idx] = back;

                next_ptr[back] = empty_min_idx;

                back = empty_min_idx;
                empty_min_idx++;
            }

            int prev = 0;
            int preNode = 0;
            // 先頭からP番目ノードを削除
            for (int i = 0; i < P; i++)
            {
                preNode = prev;
                prev = next_ptr[prev];
            }

            next_ptr[preNode] = next_ptr[prev];
            prev_ptr[next_ptr[preNode]] = preNode;
            if (N == P)
            {
                back = preNode;
            }

            // 順に列挙
            for (int p = next_ptr[0]; p != 1023; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
