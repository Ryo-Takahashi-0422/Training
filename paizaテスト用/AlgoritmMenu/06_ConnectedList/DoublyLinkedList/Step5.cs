using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.DoublyLinkedList
{
    /// <summary>
    /// 途中追加と末尾追加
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

            int[] prev_ptr = new int[1024];
            prev_ptr[0] = -1;
            prev_ptr[1023] = 0;

            // valueに値が入っていない最小インデックス
            int empty_min_idx = 1;

            int back = 0;

            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int P = int.Parse(line[1]);
            int X = int.Parse(line[2]);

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

            // P <= N 先頭からP番目ノードの前にXを挿入
            if (P <= N)
            {
                // P番目のノードを格納
                int prev = 0;
                // P - 1番目のノードを格納
                int preNode = 0;
                for (int i = 0; i < P; i++)
                {
                    preNode = prev;
                    prev = next_ptr[prev];
                }

                // 新ノード追加
                value[empty_min_idx] = X;
                next_ptr[empty_min_idx] = prev;
                prev_ptr[empty_min_idx] = preNode;

                // 前後ノードの後・前を新ノードに
                next_ptr[preNode] = empty_min_idx;
                prev_ptr[prev] = empty_min_idx;

                empty_min_idx++;
            }
            // P = N + 1　末尾にX追加
            else
            {
                // 新ノードを追加
                value[empty_min_idx] = X;
                prev_ptr[empty_min_idx] = back;
                next_ptr[empty_min_idx] = next_ptr[back];

                // 終端ノードの前・末尾ノードの次を新ノードに
                prev_ptr[next_ptr[back]] = empty_min_idx;
                next_ptr[back] = empty_min_idx;

                back = empty_min_idx;
                empty_min_idx++;
            }

            // 順に列挙
            for (int p = next_ptr[0]; p != 1023; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
