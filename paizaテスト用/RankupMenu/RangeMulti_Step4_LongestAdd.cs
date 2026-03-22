using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class RangeMulti_Step4_LongestAdd
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int M = int.Parse(line[1]);

            var num = Console.ReadLine().Split();
            int[] nums = new int[N];

            int ans = 0;
            int numTotal = 0;
            int sum = 0;
            int sumIndex = 0;

            for (int i = 0; i < N; i++)
            {
                nums[i] = int.Parse(num[i]);
                sum += nums[i];
                numTotal++;

                // 超える前まで条件を戻す→最長を算出して格納する
                while (sum > M)
                {
                    sum -= nums[sumIndex];
                    sumIndex++;
                    numTotal--;
                }

                ans = Math.Max(ans, numTotal);

            }

            Console.Write(ans.ToString());
        }
    }
}
