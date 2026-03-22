using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class InsertSort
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

            for (int i = 1; i < N; i++)
            {
                //for (int j = 0; j < i; j++)
                //{
                //    if (nums[i] < nums[j])
                //    {
                //        int temp = nums[i];
                //        nums.RemoveAt(i);
                //        nums.Insert(j, temp);
                //        break;
                //    }
                //}

                int key = nums[i];
                int j = i - 1;

                while (j >= 0 && nums[j] > key)
                {
                    nums[j + 1] = nums[j]; // 右へずらす
                    j--;
                }
                nums[j + 1] = key;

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
