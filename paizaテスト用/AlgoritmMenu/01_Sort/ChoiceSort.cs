using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class ChoiceSort
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            List<int> nums = new List<int>();

            line = Console.ReadLine().Split();
            foreach (var l in line)
            {
                nums.Add(int.Parse(l));
            }

            for (int i = 0; i < N - 1; i++)
            {
                int key = int.MaxValue;
                int index = int.MaxValue;
                for (int k = i; k < N; k++)
                {
                    if (key > nums[k])
                    {
                        key = nums[k];
                        index = k;
                    }
                }
                int j = index - 1;

                nums[index] = nums[i];
                nums[i] = key;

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
