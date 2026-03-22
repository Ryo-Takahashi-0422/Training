using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu
{
    class RangeMulti_Step3
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            int N = int.Parse(line[0]);
            int M = int.Parse(line[1]);

            var num = Console.ReadLine().Split();
            int[] nums = new int[N];

            int ans = -1;
            int numTotal = 0;
            int sum = 0;
            int sumIndex = 0;
            for (int i = 0; i < N; i++)
            {
                nums[i] = int.Parse(num[i]);
                sum += nums[i];
                numTotal++;

                while (sum >= M)
                {
                    if (sum == M)
                    {
                        ans = numTotal;
                    }
                    ans = Math.Min(ans, numTotal);
                    sum -= nums[sumIndex];
                    sumIndex++;
                    numTotal--;
                }
            }

            Console.Write(ans.ToString());

            //int[] rangeAddResult = new int[N];
            //int rangeResult = 0;
            //for (int i = 0; i < N; i++)
            //{
            //    rangeResult += nums[i];
            //    rangeAddResult[i] = rangeResult;
            //}

            ////List<List<int>> results = new List<List<int>>(N);
            //for (int i = 1; i <= N; i++)
            //{
            //    List<int> r = new List<int>();
            //    int result = 0;
            //    int diffIndex = 0;
            //    for (int j = i; j <= N; j++)
            //    {
            //        if (j == i)
            //        {
            //            result += rangeAddResult[i - 1];
            //        }
            //        else
            //        {
            //            result += rangeAddResult[i + diffIndex] - rangeAddResult[diffIndex];
            //            diffIndex++;
            //        }

            //        r.Add(result);
            //        if (result >= M)
            //        {
            //            Console.Write(i.ToString());
            //            return;
            //        }
            //        result = 0;

            //    }
            //    diffIndex = 0;
            //    //results.Add(r);
            //}

            //int index = -1;

            //if (index == -1)
            //{
            //    Console.Write(index.ToString());
            //}
            //else
            //{
            //    index++;
            //    Console.Write(index.ToString());
            //}




            //var line = Console.ReadLine().Split();
            //int N = int.Parse(line[0]);
            //int M = int.Parse(line[1]);

            //var num = Console.ReadLine()
            //    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            //int[] nums = new int[N];
            //for (int i = 0; i < N; i++)
            //    nums[i] = int.Parse(num[i]);

            //int left = 0;
            //long sum = 0;
            //int answer = int.MaxValue;

            //for (int right = 0; right < N; right++)
            //{
            //    sum += nums[right];

            //    while (sum >= M)
            //    {
            //        if (sum == M)
            //        {
            //            answer = Math.Min(answer, right - left + 1);
            //        }

            //        sum -= nums[left];
            //        left++;
            //    }
            //}

            //Console.WriteLine(answer == int.MaxValue ? -1 : answer);



            //var line = Console.ReadLine().Split();
            //if (line.Length < 2) return;
            //int N = int.Parse(line[0]);
            //int M = int.Parse(line[1]);

            //int[] nums = new int[N];

            //// 入力形式が「1行」でも「N行」でも対応できる読み込み方
            //string allInput = System.Console.In.ReadToEnd();
            ////string[] splitInput = allInput.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            //var line2 = Console.ReadLine().Split();
            //for (int i = 0; i < N; i++)
            //{
            //    //nums[i] = int.Parse(splitInput[i]);
            //    nums[i] = int.Parse(line2[i]);
            //}

            //int left = 0;
            //long sum = 0;
            //int answer = int.MaxValue;

            //for (int right = 0; right < N; right++)
            //{
            //    sum += nums[right];

            //    // 「sumがM以上」である限り、左端を削って最小の長さを探る
            //    while (sum >= M)
            //    {
            //        // 条件を満たしているので、現在の長さを記録
            //        answer = Math.Min(answer, right - left + 1);

            //        sum -= nums[left];
            //        left++;
            //    }
            //}

            //Console.WriteLine(answer == int.MaxValue ? -1 : answer);
        }
    }
}
