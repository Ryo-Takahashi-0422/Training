using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class RankMulti_Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            long M = long.Parse(line[1]);

            var num = Console.ReadLine().Split();
            long[] nums = new long[N];

            long ans = 1, ansCnt = 0, left = 0;
            long result = long.MaxValue;

            for (long right = 0; right < N; right++)
            {
                nums[right] = long.Parse(num[right]);
                ans *= nums[right];
                ansCnt++;

                // 0
                if (ans == 0)
                {
                    left = right + 1;
                    ans = 1;
                    ansCnt = 0;
                }
                //1,2
                else
                {
                    if (M == 1 && ans == 1)
                    {
                        Console.Write("1");
                        return;
                    }

                    while (ans >= M)
                    {
                        result = Math.Min(ansCnt, result);
                        ans /= nums[left];
                        left++;
                        ansCnt--;
                    }
                }
            }

            Console.Write(result.ToString());
        }
    }
}
