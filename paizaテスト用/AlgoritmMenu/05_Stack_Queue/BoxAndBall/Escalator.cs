using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu._05_Stack_Queue.BoxAndBall
{
    /// <summary>
    /// paiza ビルにあるエスカレーターは全長 K メートルあり、 1 秒で 1 メートル進みます。
    /// また paiza ビルに勤める社員が N 人おり、 i 番目の社員は時刻 A_i にエスカレーターに乗ります。
    /// 各社員がエスカレーターに乗った直後に、エスカレーター上にいる人数をそれぞれ答えてください。
    /// ただしある時刻にエスカレーターに乗る社員と降りる社員がいた場合、これは同時におこなわれます。
    /// 
    /// 入力される値
    /// N K
    /// A_1...A_N
    /// 
    /// 期待する出力
    ///社員 i がエスカレーターに乗った直後に、エスカレーター上にいる人数 E_i を改行区切りで出力してください。
    ///末尾には改行を入れ、余計な文字、空行を含んではいけません。
    ///E_1
    ///...
    ///E_N
    ///
    /// 条件
    ///すべてのテストケースにおいて、以下の条件をみたします。
    /// N, A_i は 1 以上 50,000 未満
    /// 1 ≦ A_1< ... < A_N< 50,000
    /// K は 1 以上 100 未満
    /// 
    /// 入力例
    /// 4 3
    /// 1 3 4 6
    /// 
    /// </summary>
    class Escalator
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int K = int.Parse(line[1]);

            line = Console.ReadLine().Split();
            Queue<int> a = new Queue<int>();
            Queue<int> dequeTime = new Queue<int>();
            int last = 0;
            for (int i = 0; i < N; i++)
            {
                int num = int.Parse(line[i]);
                a.Enqueue(num);
                dequeTime.Enqueue(num + K);
                last = num;
            }

            Queue<int> elev = new Queue<int>();
            for (int i = 1; i <= last; i++)
            {
                // 降りる
                if (dequeTime.Peek() == i)
                {
                    elev.Dequeue();
                    dequeTime.Dequeue();
                }

                // 乗る
                if (a.Peek() == i)
                {
                    elev.Enqueue(0);
                    Console.WriteLine(elev.Count());
                    a.Dequeue();
                }

            }
        }
    }
}
