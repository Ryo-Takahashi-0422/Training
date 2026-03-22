using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.BinarySearch
{
    class NumberOfIntegersInRange
    {
        static void Process()
        {
            var n = int.Parse(Console.ReadLine());
            var line = Console.ReadLine().Split();

            long[] nums = new long[n];
            long cnt = 0;
            foreach (var l in line)
            {
                nums[cnt] = int.Parse(l);
                cnt++;
            }

            var newNums = nums.OrderBy(x => x).ToArray();

            var q = int.Parse(Console.ReadLine());
            for (int i = 0; i < q; i++)
            {
                line = Console.ReadLine().Split();
                long lowerBound = long.Parse(line[0]);
                long upperBound = long.Parse(line[1]);

                // 閉区間としてleftを求める
                // leftは、これ以降はlowerBound以上となる区間となる。
                long left = LowerBound(newNums, lowerBound);

                // 開区間(+1)としてrightを求める
                // rightは、これ以降はupperBoundよりも大きくなる区間となる。
                long right = LowerBound(newNums, upperBound + 1);

                // 閉区間-閉区間ではなく開区間-閉区間(半開区間)とすることで
                // 配列インデクスによる個数の１個ずれを解消している
                // つまり半開区間は「空」と「1個」を区別できる
                // もし閉区間、閉区間で求めると、
                // 1 2 3 4 10のようなケースにおける 2 2→1個 5 5→0個でも、
                // 区間としては1,1、4,4となり、差分が0で区分けが付かない
                Console.WriteLine((right - left).ToString());
            }
        }

        // x以上が初めて現れるインデックスを返す
        static long LowerBound(long[] a, long x)
        {
            long left = 0;
            long right = a.Length;   // [left, right)

            while (left < right)
            {
                long mid = (left + right) / 2;

                // a[mid]以下は全て解ではない→mid+1~rightを探索する
                if (a[mid] < x)
                    left = mid + 1;
                // a[mid]は解の可能性がある→left~midを探索する
                else
                    right = mid;
            }

            return left;
        }
    }
}
