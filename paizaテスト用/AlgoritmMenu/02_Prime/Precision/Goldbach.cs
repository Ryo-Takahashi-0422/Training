using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Prime.Precision
{
    class Goldbach
    {
        static void Process()
        {
            int N = int.Parse(Console.ReadLine());
            int divN = N / 2;
            int prime = divN;

            for (int i = 1; i < divN; i++)
            {
                // 素数で無ければデクリメントして次の処理
                if (!CheckPrime(prime))
                {
                    prime--;
                    continue;
                }

                // 素数なら引いた値も素数チェック
                int diff = N - prime;
                if (!CheckPrime(diff))
                {
                    prime--;
                    continue;
                }
                else
                {
                    if (prime <= diff)
                    {
                        Console.WriteLine(prime);
                        Console.WriteLine(diff);
                        return;
                    }
                    else
                    {
                        Console.WriteLine(diff);
                        Console.WriteLine(prime);
                        return;
                    }
                }
            }
        }

        static bool CheckPrime(int num)
        {
            for (int i = 2; i * i <= num; i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
