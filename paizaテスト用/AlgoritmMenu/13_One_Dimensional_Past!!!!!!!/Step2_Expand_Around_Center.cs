using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// 中心拡張法による解法
    /// </summary>
    class Step2_Expand_Around_Center
    {
        static void Process()
        {
            var N = Console.ReadLine();

            Queue<int> preIndexCheckNums = new Queue<int>();
            int ans = 0;


            for (int i = 0; i < N.Length; i++)
            {
                // 奇数
                int l = i;
                int r = i;

                while (l >= 0 && r < N.Length && N[l] == N[r])
                {
                    ans++;
                    l--;
                    r++;
                }

                // 偶数
                l = i - 1;
                r = i;

                while (l >= 0 && r < N.Length && N[l] == N[r])
                {
                    ans++;
                    l--;
                    r++;
                }
            }

            Console.Write(ans.ToString());
        }
    }
}
