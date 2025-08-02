using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo3
{
    internal class CustomUnput
    {
        static void Main()
        {
            int n, m;
            Console.WriteLine("Enter the no of rows and columns: ");
            n = Convert.ToInt32(Console.ReadLine());
            m= Convert.ToInt32(Console.ReadLine());
            int[,] a = new int[n,m];
            for(int i = 0; i < a.GetLength(0); i++)
            {
                for(int j = 0; j < a.GetLength(n-1); j++)
                {
                    a[i, j] = Convert.ToInt32(Console.ReadLine());

                }
            }
            for(int i=0;i< a.GetLength(0); i++)
            {
                for(int j = 0; j < a.GetLength(1); j++)
                {
                    Console.Write(a[i,j]+" ");
                }
                Console.WriteLine();
            }

        }
    }
}
