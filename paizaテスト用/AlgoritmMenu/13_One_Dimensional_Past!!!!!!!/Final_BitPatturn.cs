using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._13_One_Dimensional_Past_______
{
    /// <summary>
    /// 整数 N が与えられます。
    /// 以下のすべての条件を満たす数列の個数を求めてください。
    /// ・数列の要素数が 1 以上
    /// ・数列の各要素が 1 以上 N 以下
    /// ・数列の要素数を L としたとき、1 ≦ i ＜ j ≦ L について常に「i 番目の要素の popcount ＜ j 番目の要素の
    /// popcount」(popcount は 2 進数表記に含まれる 1 の個数)
    /// ただし、値が非常に大きくなる場合があるため、条件を満たす数列の個数を 998244353 
    /// で割った余りを出力してください。
    /// 
    /// ビットで組み合わせの数を網羅する自己流
    /// </summary>
    class Final_BitPatturn
    {
        static void Process()
        {
            var N = long.Parse(Console.ReadLine());

            long cnt = 0;
            long[] nums = new long[N + 1];
            long maxNumber = 0;

            for (long i = 1; i <= N; i++)
            {
                long temp = i;
                cnt = 0;
                while (temp > 0)
                {
                    if ((temp & 1) == 1)
                    {
                        cnt++;
                    }

                    temp >>= 1;
                }

                nums[i] = cnt;
                maxNumber = Math.Max(maxNumber, cnt);
            }

            long[] numNumbers = new long[maxNumber + 1];
            foreach (var num in nums)
            {
                numNumbers[num]++;
            }

            long ans = 0;
            long mod = 998244353;
            long maxBitVal = (long)Math.Pow(2, numNumbers.Length - 1) - 1;


            // i : 組み合わせの総数
            for (long i = 1; i <= maxNumber; i++)
            {
                if (i == 1)
                {
                    ans += (numNumbers.Sum() - 1) % mod;
                    continue;
                }
                // 組み合わせ数が2以上
                // jは
                for (long j = 1; j <= maxBitVal; j++)
                {
                    // 1 ~ maxBitValで、1が立っている数がi個の場合、
                    // 要素numnumbers同士を乗算し、ansに加算する
                    long temp = j;
                    cnt = 0;
                    while (temp > 0)
                    {
                        if ((temp & 1) == 1)
                        {
                            cnt++;
                        }

                        temp >>= 1;
                    }

                    if (cnt == i)
                    {
                        long bit = j;
                        long index = 1;
                        long val = 1;
                        while (bit > 0)
                        {
                            if ((bit & 1) == 1)
                            {
                                val *= numNumbers[index];
                                val %= mod;
                            }
                            bit >>= 1;
                            index++;
                        }

                        ans += val;
                        ans %= mod;
                    }
                }
            }

            Console.Write(ans.ToString());
        }
    }
}
