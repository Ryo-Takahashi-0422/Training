using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._07_HashTable
{
    class OpenAddress1
    {
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            int n = line[0];

            int[] hashTable = new int[10];
            for (int i = 0; i < hashTable.Length; i++)
            {
                hashTable[i] = -1;
            }

            for (int i = 0; i < n; i++)
            {
                var x = int.Parse(Console.ReadLine());
                int temp = 1;

                int hash = x % 10;
                if (hashTable[hash] != -1)
                {
                    while (true)
                    {
                        hash = (hash + 1) % 10;
                        if (hashTable[hash] == -1)
                        {
                            break;
                        }
                        temp++;
                    }
                }

                hashTable[hash] = x;
            }

            foreach (var hash in hashTable)
            {
                Console.WriteLine(hash);
            }
        }
    }
}
