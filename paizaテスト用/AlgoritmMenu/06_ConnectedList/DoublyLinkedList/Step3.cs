using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.DoublyLinkedList
{
    /// <summary>
    /// N 個の要素からなる数列 A と数値 K が与えられます。
    /// A のすべての要素を順に双方向リストの末尾に追加したのち、
    /// 双方向リストの末尾から K 個の要素を削除してください。
    /// 最後に、双方向リストのデータをすべて出力してください。
    /// 入力される値
    /// N K
    /// A_1
    /// A_2
    /// ...
    /// A_N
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

            int[] prev_ptr = new int[1024];
            prev_ptr[0] = -1;
            prev_ptr[1023] = 0;

            // valueに値が入っていない最小インデックス
            int empty_min_idx = 1;

            int back = 0;

            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int K = int.Parse(line[1]);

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

            // 末尾からK個消す
            for (int i = 0; i < K; i++)
            {
                // K回、末尾一個手前のnextを終端に変えていく
                int lastNextNode = next_ptr[back];
                back = prev_ptr[back];
                next_ptr[back] = lastNextNode;

                // 終端ノードの前も忘れずに更新しておく
                prev_ptr[1023] = back;
            }

            // 順に列挙
            for (int p = next_ptr[0]; p != 1023; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
