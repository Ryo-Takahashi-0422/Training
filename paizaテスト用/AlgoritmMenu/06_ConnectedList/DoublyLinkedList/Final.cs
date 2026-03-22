using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.DoublyLinkedList
{
    /// <summary>
    /// 追加と削除
    /// </summary>
    class Final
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
            int Q = int.Parse(line[1]);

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

            for (int i = 0; i < Q; i++)
            {
                line = Console.ReadLine().Split();

                // insert
                if (line.Length == 3)
                {
                    int P = int.Parse(line[1]);
                    int X = int.Parse(line[2]);

                    // P - 1
                    int preP = 0;
                    // P
                    int pNode = 0;
                    for (int j = 0; j < P; j++)
                    {
                        preP = pNode;
                        pNode = next_ptr[pNode];
                    }

                    // 新ノード追加
                    value[empty_min_idx] = X;
                    next_ptr[empty_min_idx] = pNode;
                    prev_ptr[empty_min_idx] = preP;

                    // P - 1の次は新ノード
                    next_ptr[preP] = empty_min_idx;
                    // Pの前は新ノード
                    prev_ptr[pNode] = empty_min_idx;

                    // 末尾に追加する場合は終端ノードの前を新ノードに更新
                    if (P == N + 1)
                    {
                        prev_ptr[1023] = empty_min_idx;
                    }
                    // backは使わないが
                    back = empty_min_idx;
                    empty_min_idx++;

                    N++;
                }
                // 削除
                else
                {
                    int P = int.Parse(line[1]);

                    // P - 1ノード
                    int preP = 0;
                    // Pノード
                    int pNode = 0;

                    for (int j = 0; j < P; j++)
                    {
                        preP = pNode;
                        pNode = next_ptr[pNode];
                    }

                    // P - 1ノードの次はPノードの次のノード
                    next_ptr[preP] = next_ptr[pNode];
                    // Pノードの次のノードの前はP - 1のーど
                    prev_ptr[next_ptr[preP]] = preP;

                    // 削除が末尾なら
                    if (P == N)
                    {
                        // backは使わないが
                        back = preP;
                    }

                    N--;
                }
            }

            // 順に列挙
            for (int p = next_ptr[0]; p != 1023; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
