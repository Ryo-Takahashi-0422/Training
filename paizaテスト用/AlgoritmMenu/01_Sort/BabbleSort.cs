using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class BabbleSort
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            List<int> nums = new List<int>();

            line = Console.ReadLine().Split();
            foreach (var l in line)
            {
                nums.Add(int.Parse(l));
            }

            for (int i = 0; i < N - 1; i++)
            {
                for (int j = N - 1; j > i; j--)
                {
                    if (nums[j - 1] > nums[j])
                    {
                        int temp = nums[j - 1];
                        nums[j - 1] = nums[j];
                        nums[j] = temp;
                    }
                }

                foreach (var n in nums)
                {
                    if (n == nums.Last())
                    {
                        Console.Write($"{n}");
                    }
                    else
                    {
                        Console.Write($"{n} ");
                    }
                }
                Console.WriteLine("");
            }
        }
    }
}
