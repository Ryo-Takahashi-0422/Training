using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu.ConnectedList.SinglyLinkedList
{
    /// <summary>
    /// N 個の要素からなる数列 A と Q 個のクエリが与えられます。 A のすべての要素を順に片方向リストの末尾へ追加したのち、 Q 個のクエリを順に処理してください。各クエリは、以下の 2 つのどちらかです。
    /// 1. INSERT P X:
    /// ・クエリ処理開始時点での片方向リストに含まれるノード数を M とします。 P <= M の場合、片方向リストの先頭から P 番目のノードの前に要素 X を挿入してください。
    /// ・ P = M + 1 の場合、片方向リストの末尾に要素 X を挿入してください。
    /// 2. ERASE P:
    /// ・片方向リストの先頭から P 番目のノードを削除してください
    ///  すべてのクエリを処理したあと、片方向リストのデータを先頭から順にすべて出力してください。
    ///  入力される値
    /// N Q
    /// A_1
    /// A_2
    /// ...
    /// A_N
    /// query_1
    /// query_2
    /// ...
    /// query_Q
    /// 1 行目に N, Q が与えられます。続く A 行に片方向リストの値を、その後に続く Q 行にクエリが与えられます。
    /// 各クエリは
    /// 1 P X
    /// または
    /// 2 P
    /// 期待する出力
    /// すべての操作後の片方向リスト B 内のノードの値を先頭から順に改行区切りで出力してください。
    /// 末尾に改行を入れ、余計な文字、空行を含んではいけません。B に要素が存在しない場合は、なにも出力する必要がありません。
    /// B_1
    /// B_2
    /// ...
    /// の形式で与えられ、最初の数値が 1 のとき INSERT 、 2 のとき ERASE を表します。
    /// INSERT のときは続いて数値 P, X が与えられます。 ERASE のときは続いて数値 P が与えられます。
    /// 
    /// 入力例1
    /// 2 1
    /// 1
    /// 2
    /// 1 1 1
    /// 
    /// 出力例1
    /// 1
    /// 1
    /// 2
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

            // 末尾ノードのインデクス
            int back = 0;

            // valueに値が入っていない最小インデックス
            int empty_min_idx = 1;

            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int Q = int.Parse(line[1]);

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

            // クエリ処理
            for (int i = 0; i < Q; i++)
            {
                line = Console.ReadLine().Split();

                // insert 先頭からP番目ノードの手前にノード挿入
                if (line.Length == 3)
                {
                    int P = int.Parse(line[1]);
                    int X = int.Parse(line[2]);

                    // P = M + 1なら末尾に追加
                    if (P == N + 1)
                    {
                        value[empty_min_idx] = X;
                        next_ptr[empty_min_idx] = -1;
                        next_ptr[back] = empty_min_idx;
                        back = empty_min_idx;
                        empty_min_idx++;
                    }

                    // P <= Mなら先頭からP番目ノードの手前に追加
                    else
                    {
                        // P番目のノード番号が入る
                        int prev = 0;
                        // P - 1番目のノード番号が入る
                        int prePIndex = 0;

                        for (int j = 0; j < P; j++)
                        {
                            prePIndex = prev;
                            prev = next_ptr[prev];
                        }

                        // 末尾に新ノードを加える
                        // 新ノードの次のノード番地は、元のP番目のノードである
                        value[empty_min_idx] = X;
                        next_ptr[empty_min_idx] = prev;

                        // P -1 番目のノードが指すノードは、新たに追加したノード(P番目)である
                        next_ptr[prePIndex] = empty_min_idx;
                        empty_min_idx++;
                    }

                    N++;
                }
                // erase 先頭からP番目ノードを削除
                else
                {
                    int P = int.Parse(line[1]);

                    // P番目のノード番号が入る
                    int prev = 0;
                    // P - 1番目のノード番号が入る
                    int prePIndex = 0;

                    for (int j = 0; j < P; j++)
                    {
                        prePIndex = prev;
                        prev = next_ptr[prev];
                    }

                    // P - 1番目のノードが指す次のノードは、削除するP番目のノードが指すノードである
                    next_ptr[prePIndex] = next_ptr[prev];
                    N--;

                    // 削除するP番目のノードが末尾ノードの場合、P - 1番目のノードが末尾となる
                    if (prev == back)
                    {
                        back = prePIndex;
                    }
                }

            }


            // 順に列挙
            for (int p = next_ptr[0]; p != -1; p = next_ptr[p])
            {
                Console.WriteLine(value[p]);
            }
        }
    }
}
