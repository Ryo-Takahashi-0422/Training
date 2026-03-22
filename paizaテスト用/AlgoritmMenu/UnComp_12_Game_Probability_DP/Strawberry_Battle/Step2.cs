using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.Strawberry_Battle
{
    /// <summary>
    /// N多し
    /// </summary>
    class Step2
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long N = line[0];

            line = Console.ReadLine().Split().Select(long.Parse).ToArray();
            long[] nums = new long[N];
            long total = 0;
            for (long i = 0; i < N; i++)
            {
                nums[i] = line[i];
                total += nums[i];
            }

            long left = 0;
            long right = 0;
            long diff = long.MaxValue;
            for (long i = 0; i < N - 1; i++)
            {
                left += nums[i];
                right = total - left;

                diff = Math.Min(diff, Math.Abs(left - right));
            }

            Console.Write(diff.ToString());
        }
    }
}
