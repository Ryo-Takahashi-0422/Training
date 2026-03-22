using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Prime.Precision
{
    /// <summary>
    /// 中国剰余定理
    /// 解が見つからない場合は、解が0となることに注意
    /// </summary>
    class ChineseRemainderTheorem
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long m1 = long.Parse(line[0]);
            long m2 = long.Parse(line[1]);
            long b1 = long.Parse(line[2]);
            long b2 = long.Parse(line[3]);

            long M1 = 0;
            long M2 = 0;

            long m1Inc = 1;
            long m2Inc = 1;

            while ((M1 < m1 * m2) && (M2 < m1 * m2))
            {
                M1 = m1 * m1Inc + b1;
                M2 = m2 * m2Inc + b2;

                if (M1 < M2)
                {
                    m1Inc++;
                }
                else if (M1 > M2)
                {
                    m2Inc++;
                }
                else
                {
                    Console.Write(M1.ToString());
                    return;
                }
            }

            Console.Write("0");
            return;
        }
    }
}
