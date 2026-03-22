using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用
{
    class B033
    {
        static void Process()
        {
            List<string> titles = new List<string>();
            List<List<string>> elements = new List<List<string>>();

            var keys = Console.ReadLine().Split();
            string col = keys[0];

            keys = Console.ReadLine().Split();
            for (int i = 0; i < int.Parse(col); i++)
            {
                titles.Add(keys[i].ToString());
            }

            var line = Console.ReadLine().Split();
            int row = int.Parse(line[0]);
            for (int i = 0; i < row; i++)
            {
                line = Console.ReadLine().Split();
                var newL = new List<String>();
                for (int j = 0; j < line.Length; j++)
                {
                    newL.Add(line[j]);
                }
                elements.Add(newL);
            }

            // 列ごとの最大長さ
            List<int> colLengthes = new List<int>();
            int jj = 0;
            foreach (var title in titles)
            {
                int len = title.Length;
                for (int i = 0; i < row; i++)
                {
                    len = Math.Max(len, elements[i][jj].Length);
                }
                colLengthes.Add(len);
                jj++;
            }

            List<string> outputs = new List<string>();

            int j2 = 0;
            for (int i = 0; i < 2 + row; i++)
            {
                outputs.Add("");

                // 1行目
                if (i == 0)
                {
                    for (int j = 0; j < titles.Count; j++)
                    {
                        string output = "";
                        if (j == 0)
                        {
                            output = "| ";
                        }
                        output += titles[j];
                        int sub = colLengthes[j] - titles[j].Count();
                        for (int k = 0; k < sub; k++)
                        {
                            output += " ";
                        }

                        if (j != titles.Count)
                        {
                            output += " | ";
                        }
                        else
                        {
                            output += " |";
                        }


                        outputs[i] += output;
                    }
                }

                // 2行目
                else if (i == 1)
                {
                    for (int j = 0; j < titles.Count; j++)
                    {
                        string output = "";
                        if (j == 0)
                        {
                            output = "|";
                        }

                        int sub = colLengthes[j];
                        for (int k = 0; k < sub + 2; k++)
                        {
                            output += "-";
                        }

                        output += "|";

                        outputs[i] += output;
                    }
                }
                // 要素
                else
                {
                    //for (int j = 0; j < titles.Count; j++)
                    //{
                    string output = "";
                    output = "| ";

                    for (int k = 0; k < titles.Count; k++)
                    {
                        if (k != 0)
                        {
                            output += " ";
                        }
                        output += elements[j2][k];

                        int sub = colLengthes[k] - elements[j2][k].Count();
                        for (int h = 0; h < sub; h++)
                        {
                            output += " ";
                        }

                        output += " |";
                    }

                    //output += " | ";

                    outputs[i] += output;
                    j2++;
                    //}
                }
            }

            foreach (var l in outputs)
            {
                Console.WriteLine(l);
            }
        }
    }
}
