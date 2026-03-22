using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.BinarySearch.LongLongArray
{
    /// <summary>
    /// 長さ L [cm] の太巻きがあり、これを n 人で分けようとしています。
    /// 太巻きにはあらかじめ k 個の切れ目が入っており、i 個目の切れ目は左端から 
    /// A_i [cm] のところに入っています。あなたは、切れ目を n-1 個選んでそこで切ることにより、
    /// 太巻きを n 分割しようとしています。n 人はみなお腹がすいているので、
    /// なるべくたくさん食べたいと思っています。切れ目の選び方を工夫したとき、
    /// 最も短い太巻きの長さを最大でいくつにできるかを答えてください。
    /// 
    /// 入力される値
    /// L n k
    /// A_1 A_2...A_k
    /// 
    /// 期待する出力
    /// 切れ目を適切に n-1 個選んで太巻きを n 分割した結果、最も短い太巻きの長さを
    /// 最大でいくつにできるかを出力してください。なお、本問の制約において、答えは必ず整数になります
    /// 
    /// 条件
    /// すべてのテストケースにおいて、以下の条件をみたします。
    /// 入力はすべて整数
    /// 10 ≦ L ≦ 10^9
    /// 1 ≦ n ≦ 100,000
    /// n-1 ≦ k ≦ 200,000
    /// 0 < A_1<A_2< ... < A_k<L
    /// 
    /// 入力例
    /// 23 5 7
    /// 2 6 9 10 12 15 19
    /// 
    /// </summary>
    class Eat_Futomaki
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int L = int.Parse(line[0]);
            int n = int.Parse(line[1]);
            int k = int.Parse(line[2]);

            line = Console.ReadLine().Split();
            int[] nums = new int[k + 1];
            nums[0] = int.Parse(line[0]);
            for (int i = 1; i < k; i++)
            {
                nums[i] = int.Parse(line[i]) - int.Parse(line[i - 1]);
            }
            nums[k] = L - int.Parse(line[k - 1]);

            int left = 0;
            int right = L; // ＊重要ポイント　切れ目の数kとしてしまっていたが、求めるmidは長さなのでLが適切
            int mid = 0;
            for (int i = 0; i < 64; i++)
            {
                mid = (left + right) / 2;

                int cnt = 0;
                int len = 0;
                foreach (var num in nums)
                {
                    len += num;
                    if (len >= mid)
                    {
                        cnt++;
                        len = 0;
                    }
                }

                if (cnt >= n)
                {
                    left = mid;
                }
                else
                {
                    right = mid;
                }
            }

            Console.Write(mid.ToString());
        }
    }
}
