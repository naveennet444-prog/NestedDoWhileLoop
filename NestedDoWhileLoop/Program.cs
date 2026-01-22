using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NestedDoWhileLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // printing 1 to 50 side by side using Nested do-while loop
            int i = 1;
            do
            {
                int j = 1;
                do
                {
                    Console.WriteLine(i + "  " + j);
                    j++;
                    i++;
                }
                while (j <= 50);
            }
            while (i <= 50);
            Console.ReadLine();
        }
    }
}
