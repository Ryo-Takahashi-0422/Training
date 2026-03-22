using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.BinarySearch.LongLongArray
{
    /// <summary>
    /// 長さ L [cm] の太巻きがあり、これを n 人で分けようとしています。
    /// 太巻きにはあらかじめ k 個の切れ目が入っており、i 個目の切れ目は左端から A_i [cm] 
    /// のところに入っています。あなたは、切れ目を n-1 個選んでそこで切ることにより、
    /// 太巻きを n 分割しようとしています。n 人はみなお腹がいっぱいなので、なるべく少なく
    /// 食べたいと思っています。切れ目の選び方を工夫したとき、最も長い太巻きの長さを最小で
    /// いくつにできるかを答えてください。
    /// 
    /// 入力される値
    /// L n k
    /// A_1 A_2...A_k
    /// 
    /// 期待する出力
    /// 切れ目を適切に n-1 個選んで太巻きを n 分割した結果、
    /// 最も長い太巻きの長さを最小でいくつにできるかを出力してください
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
    class Cut_Futomaki
    {
        /// <summary>
        /// 解のポイント：1切れの最大長を mid 以下に抑えられるか？
        /// </summary>
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long L = long.Parse(line[0]);
            long n = long.Parse(line[1]);
            long k = long.Parse(line[2]);

            line = Console.ReadLine().Split();
            long[] nums = new long[k + 1];
            nums[0] = long.Parse(line[0]);
            for (long i = 1; i < k; i++)
            {
                nums[i] = long.Parse(line[i]) - long.Parse(line[i - 1]);
            }
            nums[k] = L - long.Parse(line[k - 1]);

            // 条件NG側のmidを格納
            long left = 0;

            // 条件OK側のmidを格納
            long right = L;

            for (long i = 0; i < 64; i++)
            {
                long mid = (left + right) / 2;

                // mid以下になるように最小個数で切った結果
                long cnt = 0;
                long len = 0;
                bool isOK = true;
                foreach (var num in nums)
                {
                    // 1切れでターゲット値midを超えるので、このmidはNG
                    // →leftを更新。ここに入る場合のみNGとする。
                    if (num > mid)
                    {
                        isOK = false;
                        break;
                    }

                    // midを超えない場合のみ加算
                    if (len + num <= mid)
                    {
                        len += num;
                    }
                    // 超える場合(len + num > mid)は超えない前の値まででcnt++する。
                    // 次の判定に備えてlenにnumを保持(次のnumと加算可能か判定するため)しておく
                    else
                    {
                        cnt++;
                        len = num;
                    }
                }

                // isOK = true→一切れの大きさがmid以下であるため、最小単位1切れでの切り分けが可能。
                // これがfalseならばそもそもmidが大きすぎる。
                // mid以下で最小個数に切った結果が目標個数nより少ない
                // →まだmidを減らせる。
                if (isOK && cnt < n)
                {
                    right = mid;
                }
                // NG側のmidを格納していく
                else
                {
                    left = mid;
                }
            }

            Console.Write(right.ToString());
        }
    }
}
