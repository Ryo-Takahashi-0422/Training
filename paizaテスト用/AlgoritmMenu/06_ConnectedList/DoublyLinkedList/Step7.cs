using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.DoublyLinkedList
{
    /// <summary>
    /// L -1 からRまで削除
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

            int[] prev_ptr = new int[1024];
            prev_ptr[0] = -1;
            prev_ptr[1023] = 0;

            // valueに値が入っていない最小インデックス
            int empty_min_idx = 1;

            int back = 0;

            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int L = int.Parse(line[1]);
            int R = int.Parse(line[2]);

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

            int lNode = 0;
            int preL = 0;
            // L - 1, L番目情報
            for (int i = 0; i < L; i++)
            {
                preL = lNode;
                lNode = next_ptr[lNode];
            }

            int rNode = 0;
            int preR = 0;
            // R - 1, R番目情報
            for (int i = 0; i < R; i++)
            {
                preR = rNode;
                rNode = next_ptr[rNode];
            }

            next_ptr[preL] = rNode;
            prev_ptr[rNode] = preL;

            if (R == N + 1)
            {
                back = preL;
                prev_ptr[1023] = preL;
            }

            // 順に列挙
            for (int p = next_ptr[0]; p != 1023; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
