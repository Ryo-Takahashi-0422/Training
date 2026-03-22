using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu._05_Stack_Queue.BoxAndBall
{
    class MaxRangeAdd
    {
        /// <summary>
        /// N 個の要素からなる数列 A があります。
        /// A に含まれる連続した X 個の要素の和の最大値とその区間の左端の値を出力してください。
        /// ただし、要素の和の最大となる区間が複数ある場合はそのうちもっとも先頭の値を出力してください。
        /// たとえば、 N = 4 , A = [2, 3, 4, 1] , X = 2 とします。連続した 2 個の要素の和が最大となる区間は
        /// A の 2 番目から 3 番目まで( 3 + 4 = 7 が最大値 )なので、最大値 7 とその区間の左端の値 3 を出力します
        /// 
        /// 入力される値
        /// N X
        /// A_1 A_2 ... A_N
        /// 
        /// 期待する出力
        /// X 個の要素の和の最大値 M とその区間の左端の値 L を半角スペース区切りで出力してください。
        /// 要素の和の最大となる区間が複数ある場合はそのうちもっとも先頭の値を出力してください。
        /// M L
        /// 
        /// 条件
        /// すべてのテストケースにおいて、以下の条件をみたします。
        /// N は 1 以上 500,000 未満
        /// X は 1 以上 N 以下
        /// A_i は 1 以上 100 未満
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            long X = long.Parse(line[1]);

            line = Console.ReadLine().Split();

            Queue<long> q = new Queue<long>();
            long cnt = 0;
            long maxVal = 0;
            long add = 0;
            long first = 0;
            for (int i = 0; i < N; i++)
            {
                q.Enqueue(long.Parse(line[i]));

                add += long.Parse(line[i]);
                cnt++;

                if (cnt == X)
                {
                    if (maxVal < add)
                    {
                        maxVal = add;
                        first = q.Dequeue();
                        add -= first;
                    }
                    else
                    {
                        add -= q.Dequeue();
                    }
                    cnt--;

                }
            }

            Console.Write($"{maxVal} {first}");
        }
    }
}
