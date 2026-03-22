using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Prime.Precision
{
    /// <summary>
    /// 超良問
    /// 「全ての 3 よりも大きな平方数は 2 つの素数の和として表すことができる。」
    ///この予想が正しいかどうかを検証するために、4 以上 10^8 以下の平方数（9999 個）の中に 
    ///paiza 予想を満たさないものが存在するかを調べましょう。
    ///
    /// まずはエラトステネスの篩で素数表を作る。i*i開始が最適解なのはchatgpt情報。教科書は2 * i開始だった。
    /// →偶数ならゴールドバッハ、奇数は2+素数の形にしかなり得ないのでゴールドバッハではなく
    /// →primes[2],primes[n -2]を調べるのみ
    /// </summary>
    class Paiza_Precision_
    {
        static long maxNum = 100000000;
        static bool[] primes = new bool[maxNum + 1];

        static void Process()
        {
            bool isCorrect = true;

            // 初期化            
            for (int i = 0; i <= maxNum; i++)
            {
                primes[i] = true;
            }
            // エラトステネスの篩で素数表作成
            for (int i = 2; i * i <= maxNum; i++)
            {
                if (primes[i] == true)
                {
                    Eratos(i);
                }
            }
            primes[0] = false;
            primes[1] = false;

            // 素数表から正解を探す
            for (long i = 2; i * i <= maxNum; i++)
            {
                bool canAdd2 = false;
                long num = i * i;

                // 偶数ならゴールドバッハ
                if (num % 2 == 0)
                {
                    long divN = num / 2;
                    long prime = divN;

                    for (long q = 1; q < divN; q++)
                    {
                        // 素数で無ければデクリメントして次の処理
                        if (!primes[prime])
                        {
                            prime--;
                            continue;
                        }

                        // 素数なら引いた値も素数チェック
                        long diff = num - prime;
                        if (!primes[diff])
                        {
                            prime--;
                            continue;
                        }
                        else
                        {
                            canAdd2 = true;
                            break;
                        }
                    }
                }
                // 奇数なら以下の特性を利用する
                // 2つの整数の和が奇数になるのは「偶数 + 奇数」の場合のみ
                // さらに素数のうち偶数のものは「2」のみ
                // N = 2 + 素数で表せるかどうかのみ判定すれば良い
                else
                {
                    if (primes[2] == true && primes[num - 2] == true)
                    {
                        canAdd2 = true;
                    }
                }
                if (!canAdd2)
                {
                    isCorrect = false;
                    Console.WriteLine((num).ToString());
                }
            }

            if (isCorrect)
            {
                Console.WriteLine("paiza's conjecture is correct.");
            }
        }

        static void Eratos(long num)
        {
            for (long i = num * num; i <= maxNum; i += num)
            {
                primes[i] = false;
            }
        }
    }
}
