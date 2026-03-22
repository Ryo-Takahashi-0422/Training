using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paizaテスト用.AlgoritmMenu._11_Segment_Tree
{
    class Step5
    {
        class Node
        {
            public bool past;
            public Node parent;
            public int index;
            public List<int> nextNode = new List<int>();
        }
        static void Process()
        {
            var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int N = line[0];

            int ans = N;
            Console.Write(ans.ToString());
            while (ans > 0)
            {
                ans = (ans - 1) / 2;
                Console.Write(" " + ans.ToString());

            }
            //int bit = 1;
            //int total = 0;
            //int startIndex = 0;
            //int preIndex = 0;
            //while (true)
            //{
            //    total += bit;
            //    bit <<= 1;
            //    startIndex = total;
            //    if (bit >= N)
            //    {
            //        break;
            //    }

            //    preIndex = startIndex;
            //}

            //Node[] nodes = new Node[total];
            //for (int i = 0; i < total; i++)
            //{
            //    Node node = new Node();
            //    node.index = i;
            //    nodes[i] = node;
            //}

            //int root = 0;

            //Recursive(root, nodes, nodes[root], total);

            //int index = N;
            //Console.Write(nodes[N].index.ToString());

            //while (true)
            //{
            //    if(nodes[index].parent == null)
            //    {
            //        break;
            //    }

            //    Node n = nodes[index].parent;
            //    Console.Write(" " + n.index);

            //    index = nodes[index].parent.index;
            //}
        }

        static void Recursive(int index, Node[] nodes, Node parent, int total)
        {
            int leftIndex = 2 * index + 1;
            int rightIndex = 2 * index + 2;

            if (leftIndex < total)
            {
                Node newLeft = new Node();
                newLeft.index = leftIndex;
                newLeft.parent = parent;
                nodes[leftIndex] = newLeft;
                Recursive(leftIndex, nodes, newLeft, total);
            }

            if (rightIndex < total)
            {
                Node newRight = new Node();
                newRight.index = rightIndex;
                newRight.parent = parent;
                nodes[rightIndex] = newRight;
                Recursive(rightIndex, nodes, newRight, total);
            }
        }
    }
}
