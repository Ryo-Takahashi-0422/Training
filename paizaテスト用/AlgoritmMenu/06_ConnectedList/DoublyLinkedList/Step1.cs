using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.DoublyLinkedList
{
    /// <summary>
    /// 双方向リストに順次追加、出力
    /// </summary>
    class Step1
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


            for (int i = 0; i < N; i++)
            {
                value[empty_min_idx] = int.Parse(Console.ReadLine());

                // 新ノードの次に元末尾ノードの次を、前に元の末尾を指定する
                next_ptr[empty_min_idx] = next_ptr[back];
                prev_ptr[empty_min_idx] = back;

                // 元の末尾のnextとその次のprevを更新する
                next_ptr[back] = empty_min_idx;
                prev_ptr[next_ptr[empty_min_idx]] = empty_min_idx;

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
