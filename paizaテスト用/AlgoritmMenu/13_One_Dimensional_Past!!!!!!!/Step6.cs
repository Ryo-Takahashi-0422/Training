using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// 整数 N が与えられます。
    /// N を 2 進数表記したビット列に含まれる 1 の個数を出力してください。
    /// </summary>
    class Step6
    {
        static void Process()
        {
            var N = int.Parse(Console.ReadLine());

            int cnt = 0;
            while (N > 0)
            {
                if ((N & 1) == 1)
                {
                    cnt++;
                }

                N >>= 1;
            }

            Console.Write(cnt.ToString());
        }
    }
}
