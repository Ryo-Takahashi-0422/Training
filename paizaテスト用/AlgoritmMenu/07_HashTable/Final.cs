using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._07_HashTable
{
    class Final
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int a = line[0];
            int b = line[1];
            int q = int.Parse(Console.ReadLine());

            List<List<int>> hashTable = new List<List<int>>();

            for (int i = 0; i < 100; i++)
            {
                List<int> t = new List<int>();
                hashTable.Add(t);
            }

            for (int i = 0; i < q; i++)
            {
                line = Console.ReadLine().Split().Select(l => int.Parse(l)).ToArray();
                var num = line[0];
                var x = line[1];

                if (num == 1)
                {
                    int hash = (a * x + b) % 100;
                    hashTable[hash].Add(x);
                }
                else
                {
                    int hash = (a * x + b) % 100;
                    if (hashTable[hash].Contains(x))
                    {
                        Console.WriteLine("Yes");
                    }
                    else
                    {
                        Console.WriteLine("No");
                    }
                }

            }

            foreach (var hash in hashTable)
            {
                int count = 0;
                foreach (var h in hash)
                {
                    if (count != hash.Count() - 1)
                    {
                        Console.Write(h + " ");
                    }
                    else
                    {
                        Console.Write(h.ToString());
                    }
                    count++;
                }

                Console.WriteLine("");
            }
        }
    }
}
