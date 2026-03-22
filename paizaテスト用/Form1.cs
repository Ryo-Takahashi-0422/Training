using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Main
{
    public partial class Form1 : Form
    {
        #region デフォルト処理
        public static class Console
        {
            public static long line;
            public static object txtBox;
            private static string currentLine = ""; // 現在組み立て中の行
            static string[] lines;
            static List<string> buffer = new List<string>(); // 確定した行のリスト

            public static void Init(string input)
            {
                lines = input.Split('\n');
                line = 0;
            }

            public static string ReadLine() => lines[line++];

            public static void Clear()
            {
                currentLine = "";
                buffer.Clear();
                if (txtBox is ListBox lb) lb.Items.Clear();
                else if (txtBox is RichTextBox rt) rt.Clear();
            }

            // Writeは「現在の行」の文字列を増やすだけ。画面には出さない。
            public static void Write(string text)
            {
                currentLine += text;
            }

            // WriteLineが呼ばれたら、組み立てていた行を「確定行」としてバッファに入れる
            public static void WriteLine(string text = "")
            {
                currentLine += text;
                buffer.Add(currentLine);
                currentLine = ""; // 次の行のためにリセット
            }

            public static void WriteLine(long value) => WriteLine(value.ToString());

            // 溜まったバッファを、正しい順番で一気にUIに反映させる
            public static void Flush()
            {
                // もしWriteだけで終わってWriteLineされていない残骸があればバッファに入れる
                if (!string.IsNullOrEmpty(currentLine))
                {
                    buffer.Add(currentLine);
                    currentLine = "";
                }

                if (buffer.Count == 0) return;

                if (txtBox is ListBox lb)
                {
                    lb.BeginUpdate();
                    lb.Items.AddRange(buffer.ToArray()); // まとめて追加（順番が保証される）
                    lb.EndUpdate();
                }
                else if (txtBox is RichTextBox rt)
                {
                    rt.AppendText(string.Join("\r\n", buffer) + "\r\n");
                }

                buffer.Clear(); // 送信済みなので空にする
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Console.line = 0;
            Console.Init(richTextBox1.Text.Replace("\r\n", "\n"));
            Console.txtBox = listBox1;
            Console.Clear();

            Process();
            Console.Flush();
        }
        #endregion デフォルト処理

        static void Process()
        {
            var line = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            var N = line[0];
            var K1 = line[1];
            var K2 = line[2];

            var a_N = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();
            var b_N = Console.ReadLine().Split().Select(x => int.Parse(x)).ToArray();

            int maxValue = 11;// 1000;

            // 使う枚数、額
            int aMin = a_N.Min() * K1;
            int[,] dp = new int[aMin + 1, maxValue + 1];
            dp[0, 0] = 1;

            // a_Nのとりうる全ての部分集合を求める
            // 全ての要素は何回でも使えるが、合計値がK1以下であるもののみとする

            for (int i = 0; i < aMin; i++)
            {
                for (int j = 0; j < maxValue; j++)
                {
                    // 使わない
                    dp[i + 1, j] += dp[i, j];

                    // 使う
                    if (j >= a_N[i])
                    {
                        dp[i + 1, j] += Math.Max(dp[i, j], dp[i, j - a_N[i]]); 
                    }
                }
            }

            int y = 0;
        } 
    }
}