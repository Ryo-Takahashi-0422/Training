using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu._05_Stack_Queue.BoxAndBall
{
    /// <summary>
    /// + -のみのRPN
    /// 入力例1
    /// 3
    /// 1 2 +
    /// 
    /// 入力例1
    /// 7
    /// 1 2 + 3 4 + -
    /// </summary>
    class ReversePolishNotation
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);

            line = Console.ReadLine().Split();

            Stack<long> s = new Stack<long>();

            foreach (var l in line)
            {
                if (l != "+" && l != "-")
                    s.Push(long.Parse(l));

                else
                {
                    // 加算
                    if (l == "+")
                    {
                        long second = s.Pop();
                        long first = s.Pop();

                        s.Push(first + second);
                    }
                    // 減算
                    else
                    {
                        long second = s.Pop();
                        long first = s.Pop();

                        s.Push(first - second);
                    }
                }
            }

            Console.Write(s.Pop().ToString());

        }
    }
}
