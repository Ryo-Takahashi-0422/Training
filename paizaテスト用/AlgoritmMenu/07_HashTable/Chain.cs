using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._07_HashTable
{
    /// <summary>
    /// チェイン法
    /// </summary>
    class Chain
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int n = line[0];

            List<List<int>> hashTable = new List<List<int>>();

            for (int i = 0; i < 10; i++)
            {
                List<int> t = new List<int>();
                hashTable.Add(t);
            }

            for (int i = 0; i < n; i++)
            {
                var x = int.Parse(Console.ReadLine());
                int temp = 1;

                int hash = x % 10;
                hashTable[hash].Add(x);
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
