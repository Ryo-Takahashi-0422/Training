using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.CommonDivisor
{
    class MaxDivisorNum
    {
        /// <summary>
        /// 複数の数の最大公約数を求める
        /// →GCDを繰り返していけばOK
        /// </summary>
        static void Process()
        {
            int N = int.Parse(Console.ReadLine());
            long g = 0;

            for (int i = 0; i < N; i++)
            {
                long x = long.Parse(Console.ReadLine());
                if (i == 0) g = x;
                else g = Gcd(g, x);
            }

            Console.WriteLine(g.ToString());
        }

        static long Gcd(long a, long b)
        {
            while (b != 0)
            {
                long t = a % b;
                a = b;
                b = t;
            }
            return a;
        }

        //static void Process()
        //{
        //    int N = int.Parse(Console.ReadLine());
        //    int[] nums = new int[N];
        //    int temp = 0;
        //    int maxIndex = 0;
        //    for (int i = 0; i < N; i++)
        //    {
        //        var line = Console.ReadLine();
        //        nums[i] = int.Parse(line);

        //        if (temp < nums[i])
        //        {
        //            temp = nums[i];
        //            maxIndex = i;
        //        }
        //        if (nums[i] == 1)
        //        {
        //            Console.Write("1");
        //            return;
        //        }
        //    }

        //    if (N == 1)
        //    {
        //        Console.Write(nums[0].ToString());
        //        return;
        //    }

        //    int Cnt = 0;
        //    int ans = 1;
        //    int result = 0;

        //    int maxNum = nums[maxIndex];

        //    for (int i = 2; i * i <= maxNum;)
        //    {
        //        int lastCnt = int.MaxValue;
        //        bool isAdd = false;
        //        // 各数字を同じiで調査
        //        for (int n = 0; n < nums.Length; n++)
        //        {
        //            // iより小さければ調査しない
        //            if (nums[n] < i)
        //            {
        //                lastCnt = Math.Min(lastCnt, Cnt);
        //                Cnt = 0;
        //                isAdd = false;
        //                continue;
        //            }

        //            if (nums[n] % i == 0)
        //            {
        //                nums[n] /= i;
        //                Cnt++;
        //                n--;
        //            }
        //            else
        //            {
        //                lastCnt = Math.Min(lastCnt, Cnt);
        //                Cnt = 0;
        //                isAdd = false;
        //            }

        //            if (Cnt > 0 && !isAdd)
        //            {
        //                result++;
        //                isAdd = true;
        //            }
        //        }

        //        // 調査対象の数列数と同じなら
        //        if (result == N)
        //        {
        //            ans *= lastCnt * i;
        //        }
        //        result = 0;
        //        i++;
        //        maxNum = nums.Max();
        //    }

        //    Console.Write(ans.ToString());
        //}
    }
}
