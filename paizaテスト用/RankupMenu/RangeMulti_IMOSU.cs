using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class RangeMulti_IMOSU
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int M = int.Parse(line[1]);

            var num = Console.ReadLine().Split();
            int[] nums = new int[N];
            int[] sums = new int[N];

            for (int i = 0; i < N; i++)
            {
                nums[i] = int.Parse(num[i]);
                sums[i] = 0;
            }

            for (int i = 0; i < M; i++)
            {
                line = Console.ReadLine().Split();
                int s = int.Parse(line[0]);
                int e = int.Parse(line[1]);
                int add = int.Parse(line[2]);

                sums[s - 1] += add;
                if (e != N)
                {
                    sums[e] -= add;
                }
            }
            int ca = 0;
            for (int i = 0; i < N; i++)
            {
                ca += sums[i];
                Console.WriteLine(nums[i] + ca);
            }
        }
    }
}
