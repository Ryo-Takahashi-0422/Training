using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu.Eucidean_Algorithm.RSA_Advanced
{
    class step2_decodeStrings
    {
        //static List<bool> primes;
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long n = long.Parse(line[0]);
            long e = long.Parse(line[1]);
            long E = long.Parse(line[2]);

            long p = 0, q = 0;

            // nが偶数ならばゴールドバッハ...はこのケースではn = prime * primeなので不要 
            //if (n % 2 == 0)
            //{
            //    // まずはエラトステネスの篩で素数表を作る
            //    primes = new List<bool>();
            //    for (long i = 0; i < n; i++)
            //    {
            //        primes.Add(true);
            //    }
            //    p = GoldBach(n / 2);
            //    q = n - p;
            //}
            //// nが奇数ならば2 + 素数の形になるか
            //else
            //{
            p = GetPrimeMulNum(n);
            q = n / p;
            //}

            long n_ = (p - 1) * (q - 1);

            var db = CheckPrime(p);
            db = CheckPrime(q);

            // d = e^-1である→拡張ユークリッドのxで求まる
            long d = ExEucidean(e, n_, out long x, out long y);
            d = x;
            d = (d + n_) % n_;

            // E^dを求める
            long M = ModPow(E, d, n);
            var r = Convert.ToString(M, 2);
            // 文字列数が28未満のケースあり
            while (r.Length < 28)
            {
                string newS = "0" + r;
                r = newS;
            }

            var s0 = r.Substring(0, 7);
            var s1 = r.Substring(7, 7);
            var s2 = r.Substring(14, 7);
            var s3 = r.Substring(21, 7);

            char code0 = (char)Convert2StringtoInt(s0);
            char code1 = (char)Convert2StringtoInt(s1);
            char code2 = (char)Convert2StringtoInt(s2);
            char code3 = (char)Convert2StringtoInt(s3);

            string result = "";

            if (code0 != '0') result += code0.ToString();
            if (code1 != '0') result += code1.ToString();
            if (code2 != '0') result += code2.ToString();
            if (code3 != '\0') result += code3.ToString();

            Console.WriteLine(result);
        }

        static int Convert2StringtoInt(string s)
        {
            int result = 0;
            int bit = 64;
            foreach (var c in s)
            {
                int num = int.Parse(c.ToString());
                if (num == 1)
                {
                    result += bit;
                }
                bit >>= 1;
            }

            return result;
        }

        static long GoldBach(long a)
        {
            var r = a;

            while (r > 2)
            {
                r = r - 1;
                // 素数か判定
                //素数でなければ次のループ
                if (CheckPrime(r))
                {
                    // 素数ならa - rが素数か判定
                    if (CheckPrime(a - r))
                    {
                        return r;
                    }
                }
            }

            return r;
        }

        static bool CheckPrime(long a)
        {
            for (int i = 2; i * i <= a; i++)
            {
                if (a % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        static long GetPrimeMulNum(long a)
        {
            for (int i = 2; i * i <= a; i++)
            {
                if (a % i == 0)
                {
                    return i;
                }
            }

            return 0;
        }

        static long ExEucidean(long a, long b, out long x, out long y)
        {
            var c = a;

            if (b != 0)
            {
                c = ExEucidean(b, a % b, out y, out x);
                y = y - (a / b) * x;
            }
            else
            {
                x = 1;
                y = 0;
            }

            return c;
        }

        static long ModMul(long a, long e, long mod)
        {
            long result = 0;
            a %= mod;
            while (e > 0)
            {
                if ((e & 1) == 1)
                {
                    result += +a;
                    result %= mod;
                }

                a <<= 1;
                a %= mod;
                e >>= 1;
            }

            return result;
        }

        static long ModPow(long a, long e, long mod)
        {
            long result = 1;
            a %= mod;

            while (e > 0)
            {
                if ((e & 1) == 1)
                {
                    result = ModMul(result, a, mod);
                }

                a = ModMul(a, a, mod);
                e >>= 1;
            }

            return result;
        }
    }
}
