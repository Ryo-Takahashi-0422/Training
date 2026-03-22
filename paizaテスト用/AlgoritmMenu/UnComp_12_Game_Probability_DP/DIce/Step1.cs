using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._12_Game_Probability_DP.DIce
{
    class Step1
    {
        static void Process()
        {
            var N = int.Parse(Console.ReadLine());
            float ans = 0;
            for (int i = 0; i < N; i++)
            {
                var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
                float percent = line[0] / 100.0f;
                ans += percent * line[1];

            }

            Console.Write(ans.ToString());

        }
    }
}
