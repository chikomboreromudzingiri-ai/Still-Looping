using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int r;
            int iSumEven = 0, iCountOdd = 0, iCountEven = 0, iSumOdd = 0;

            Console.Write("Number of ranndom numbers to generate: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine();

            for (int i = 1; i <= n ; i++)
            {
                r = random.Next(0, 31);
                Console.Write(r.ToString() + " ");

                if (r % 2 == 0)
                {
                    iCountEven++;
                    iSumEven += r;
                }
                else
                {
                    iCountOdd++;
                    iSumOdd += r;
                }

            }

            Console.WriteLine();
            Console.WriteLine();

            double dPercentageEven = iCountEven * 100 / n;
            double dPercentageOdd = iCountOdd * 100 / n;
            double dAvgEven = iSumEven / iCountEven;
            double dAvgOdd = iSumOdd/ iCountOdd;

            Console.WriteLine("Percentage of even numbers   : "+ dPercentageEven.ToString() +  "%");
            Console.WriteLine("Percentage of odd numbers    : " + dPercentageOdd.ToString() +  "%");
            Console.WriteLine("Average of even numbers      : " + dAvgEven.ToString("F2"));
            Console.WriteLine("Average of odd numbers       : " + dAvgOdd.ToString("F2"));


            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
