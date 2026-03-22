using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.RankupMenu._05_Stack_Queue.BoxAndBall
{
    /// <summary>
    /// N 文字の 括弧列 S が与えられます。与えられた 括弧列 が 正しい括弧列 かどうか判定してください。
    ///ここで、 括弧列 とは以下のように定義します。
    ///* (または ) または空文字のみで構成される文字列
    ///また、 正しい括弧列 とは以下のように定義します。
    ///1. 空文字列は正しい括弧列である。
    ///2. 文字列 s が正しい括弧列であるとき、 ( + s + ) は正しい括弧列である。
    ///3. 文字列 s, t が正しい括弧列であるとき、 s + t は正しい括弧列である。
    ///たとえば、以下の文字列はすべて 正しい 括弧列です。
    ///()
    ///(())
    ///() ()
    ///(()())
    ///((((())())()))
    ///また、以下の文字列はすべて 正しくない 括弧列です。
    ///)(
    ///(
    ///())
    ///((())
    ///(()()))((()())()
    /// </summary>
    class BracketsArray
    {
        static void Process()
        {
            var line = Console.ReadLine().Split();
            long N = long.Parse(line[0]);
            if (N == 1)
            {
                Console.Write("No");
                return;
            }

            var line2 = Console.ReadLine();

            // スタックを用いずに規則性を利用する解法
            //long num = 0;
            //foreach (var l in line2)
            //{
            //    if (l == '(')
            //    {
            //        num++;
            //    }
            //    else
            //    {
            //        num--;
            //    }

            //    if (num < 0)
            //    {
            //        Console.Write("No");
            //        return;
            //    }
            //}

            //Console.Write("Yes");


            // スタックを用いる解法
            Stack<string> s = new Stack<string>();
            foreach (var l in line2)
            {
                if (s.Count > 0 && s.Peek() == "(" && l == ')')
                {
                    s.Pop();
                }
                else
                {
                    s.Push(l.ToString());
                }
            }

            if (s.Count() == 0)
            {
                Console.Write("Yes");
            }
            else
            {
                Console.Write("No");
            }
        }
    }
}
