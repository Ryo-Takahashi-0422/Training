using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// 文字列 S が与えられます。
    /// S に含まれる連続部分文字列のうち、回文であるものの個数を出力してください。
    /// ただし、回文である文字列とは以下のようなものを指します。
    /// ・i 文字目と {|string| - (i - 1) }
    /// 文字目が常に等しい 1 文字以上からなる文字列(1 ≦ i ≦ |string|, |string| は文字列 string の文字数)
    /// 
    /// 入力される値
    /// 入力は以下のフォーマットで与えられます。
    /// S
    /// ・1 行目には 文字列 S が与えられます。
    /// ・入力は合計で 1 行からなり、入力値最終行の末尾に改行が１つ入ります。
    /// 
    /// 期待する出力
    /// S に含まれる部分文字列のうち、回文であるものの個数を出力してください。
    /// 
    /// 条件
    /// すべてのテストケースにおいて、以下の条件をみたします。
    /// ・2 ≦ |S| ≦ 10000
    /// ・|S| は 文字列 S の文字数
    /// ・S は英子文字のみからなる
    /// 
    /// 入力例
    /// abcbada
    /// 10
    /// 
    /// aca
    /// 4
    /// 
    /// aaaaaaaa
    /// 36
    /// </summary>
    class Step2_Original
    {
        static void Process()
        {
            var N = Console.ReadLine();

            Queue<int> preIndexCheckNums = new Queue<int>();
            int ans = 0;


            for (int i = 1; i < N.Length; i++)
            {
                char curString = N[i];
                if (i > 1)
                {
                    // 継続チェック
                    if (preIndexCheckNums.Count() > 0)
                    {
                        int curQueueCnt = preIndexCheckNums.Count();
                        for (int j = 0; j < curQueueCnt; j++)
                        {
                            int continueCheckIndex = preIndexCheckNums.Dequeue();
                            if (N[continueCheckIndex - 1] == N[i])
                            {
                                ans++;

                                if (continueCheckIndex - 1 > 0)
                                {
                                    preIndexCheckNums.Enqueue(continueCheckIndex - 1);
                                }
                            }
                        }
                    }

                    char prepreString = N[i - 2];
                    // 前々項チェック
                    if (curString == prepreString)
                    {
                        ans++;
                        // 継続チェック発生
                        if (i - 2 > 0)
                        {
                            preIndexCheckNums.Enqueue(i - 2);
                        }
                    }
                }

                char preString = N[i - 1];
                // 前項チェック 同一文字が続くケースを想定
                if (curString == preString)
                {
                    ans++;
                    // 継続チェック発生
                    if (i - 1 > 0)
                    {
                        preIndexCheckNums.Enqueue(i - 1);
                    }
                }
            }

            ans += N.Length;
            Console.Write(ans.ToString());
        }
    }
}
