using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// 
    /// もはや覚えておきたいレべルのDP問題
    /// 
    /// 文字列 S が与えられます。
    /// S をそれぞれが回文である 1 つ以上の文字列に分割するとき、必要な最小の分割回数を出力してください。
    /// ただし、回文である文字列とは以下のようなものを指します。
    /// ・i 文字目と {|string| - (i - 1) }
    /// 文字目が常に等しい 1 文字以上からなる文字列(1 ≦ i ≦ |string|, |string| は文字列 string の文字数)
    /// また、文字列の分割は以下の操作を 1 回とし、分割後の文字列を分割前の順序で連結したものと、
    /// 分割前の文字列が一致する必要があります。
    /// ・1 つの文字列をそれぞれが 1 文字以上である 2 つの文字列に分ける操作
    /// 
    /// 入力例
    /// abcdcbabcba
    /// 
    /// 解法
    /// 回文の判定は中央拡張法
    /// dp[]はその文字の取り得る最小分割個数
    /// 回文の左端がl文字目なら、0～i-1はその回文には含まれない。
    /// また、dp[i - 1]にはそこまでの最小分割数が格納されている。
    /// 
    /// dp[r]はdp[l - 1] + 1もしくはdp[r]の小さいほうである。
    /// ただしl = 0の場合はdp[l](文字列の開始位置なので1)となる。
    /// 
    /// dp[r]だけの更新でOK。理由は
    /// ①求めたいのはdp[N]
    /// ②必ず全ての文字に対して中央拡張を試行するため、最小分割数であるd[r]に
    /// 　基づいたr + 1以降の分割計算が行われる。
    /// よってdp[l]～dp[r-1]は更新不要
    /// 
    /// </summary>
    class Step3_Divide_Palindrome
    {
        static void Process()
        {
            var N = Console.ReadLine();
            int[] dp = new int[N.Length];
            for (int i = 1; i < N.Length; i++)
            {
                dp[i] = N.Length + 1;
            }
            dp[0] = 1;

            for (int i = 1; i < N.Length; i++)
            {
                // 偶数
                int l = i - 1;
                int r = i;
                while (l >= 0 && r < N.Length && N[l] == N[r])
                {
                    if (l != 0)
                    {
                        dp[r] = Math.Min(dp[r], dp[l - 1] + 1);
                    }
                    else
                    {
                        dp[r] = dp[l];
                    }

                    l--;
                    r++;
                }


                // 奇数
                l = i;
                r = i;
                while (l >= 0 && r < N.Length && N[l] == N[r])
                {
                    if (l != 0)
                    {
                        dp[r] = Math.Min(dp[r], dp[l - 1] + 1);
                    }
                    else
                    {
                        dp[r] = dp[l];
                    }

                    l--;
                    r++;
                }

            }

            Console.Write(dp[N.Length - 1].ToString());
        }
    }
}
