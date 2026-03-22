using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// マナッハー法での解
    /// </summary>
    class Step2_Manacher
    {
        static void Process()
        {

            var N = Console.ReadLine();

            Console.Write(Manacher(N).ToString());
        }

        static long Manacher(string s)
        {
            string t = "#" + string.Join("#", s.ToCharArray()) + "#";
            int n = t.Length;

            int[] p = new int[n];

            int center = 0;
            int right = 0;

            for (int i = 0; i < n; i++)
            {
                int mirror = 2 * center - i;

                if (i < right)
                    p[i] = Math.Min(right - i, p[mirror]);

                while (i - p[i] - 1 >= 0 &&
                       i + p[i] + 1 < n &&
                       t[i - p[i] - 1] == t[i + p[i] + 1])
                {
                    p[i]++;
                }

                if (i + p[i] > right)
                {
                    center = i;
                    right = i + p[i];
                }
            }

            long ans = 0;

            foreach (var v in p)
                ans += (v + 1) / 2;

            return ans;
        }
    }
}
