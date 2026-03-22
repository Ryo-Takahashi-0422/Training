using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用
{
    class Desert
    {
        static void Process()
        {
            var first = Console.ReadLine().Split();
            int X = int.Parse(first[0]);
            long F = long.Parse(first[1]);
            int N = int.Parse(first[2]);

            // 補給不要なら早期リターン
            if (X <= F)
            {
                Console.WriteLine(0);
                return;
            }

            var oasis = new List<Tuple<int, int>>(N);
            for (int i = 0; i < N; i++)
            {
                var s = Console.ReadLine().Split();
                int d = int.Parse(s[0]);
                int g = int.Parse(s[1]);
                oasis.Add(Tuple.Create(d, g));
            }

            // 距離順にソート
            oasis.Sort((a, b) => a.Item1.CompareTo(b.Item1));

            // 目的地も追加
            oasis.Add(Tuple.Create(X, 0));

            // key:補給量, value:個数
            var dict = new SortedDictionary<long, int>();

            long water = F;
            int prev = 0;
            int ans = 0;

            foreach (var t in oasis)
            {
                int d = t.Item1;
                int g = t.Item2;

                int dist = d - prev;

                // 必要な距離を走れない → 過去に見た最大gを使う
                while (water < dist)
                {
                    if (dict.Count == 0)
                    {
                        Console.WriteLine("-1");
                        return;
                    }

                    var last = GetLast(dict);
                    long maxG = last.Key;

                    // 取り出す
                    if (dict[maxG] == 1) dict.Remove(maxG);
                    else dict[maxG]--;

                    water += maxG;
                    ans++;
                }

                // 移動
                water -= dist;
                prev = d;

                // 今のオアシスの補給量を登録
                if (!dict.ContainsKey(g)) dict[g] = 1;
                else dict[g]++;
            }

            Console.WriteLine(ans);
        }

        /// <summary>
        /// 最後の要素を取得
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        static KeyValuePair<long, int> GetLast(SortedDictionary<long, int> dict)
        {
            var e = dict.GetEnumerator();
            KeyValuePair<long, int> last = default(KeyValuePair<long, int>);
            while (e.MoveNext()) last = e.Current;
            return last;
        }
    }
}
