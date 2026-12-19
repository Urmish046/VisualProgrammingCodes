using System;

namespace SalesApp
{
    class Program
    {
        static void Main(string[] args)
        {
            const int PERSONS = 4;
            const int MONTHS = 3;

            string[] names = new string[PERSONS];
            double[,] sales = new double[PERSONS, MONTHS];
            double[] total = new double[PERSONS];
            double[] average = new double[PERSONS];

            // 1. Accept names and sales
            for (int i = 0; i < PERSONS; i++)
            {
                Console.Write("Enter name of salesperson " + (i + 1));
                names[i] = Console.ReadLine();

                for (int j = 0; j < MONTHS; j++)
                {
                    double value;
                    Console.Write("  Sales for Month " + (j + 1) );

                    while (!double.TryParse(Console.ReadLine(), out value) || value < 0)
                    {
                        Console.Write("  Invalid input. Enter a positive number: ");
                    }

                    sales[i, j] = value;
                }
                Console.WriteLine();
            }

            for (int i = 0; i < PERSONS; i++)
            {
                total[i] = 0;
                for (int j = 0; j < MONTHS; j++)
                {
                    total[i] += sales[i, j];
                }
                average[i] = total[i] / MONTHS;
            }

            double[] lowest = new double[MONTHS];
            for (int j = 0; j < MONTHS; j++)
            {
                lowest[j] = sales[0, j];
                for (int i = 1; i < PERSONS; i++)
                {
                    if (sales[i, j] < lowest[j])
                        lowest[j] = sales[i, j];
                }
            }

            int topIndex = 0;
            for (int i = 1; i < PERSONS; i++)
            {
                if (total[i] > total[topIndex])
                    topIndex = i;
            }

            // 4. Display results in a table
            Console.WriteLine(" MONTHLY SALES REPORT");
            Console.WriteLine("{0,-15}{1,10}{2,10}{3,10}{4,12}{5,12}",
                "Salesperson", "Month 1", "Month 2", "Month 3", "Total", "Average");

            for (int i = 0; i < PERSONS; i++)
            {
                Console.WriteLine("{0,-15}{1,10}{2,10}{3,10}{4,12}{5,12:F2}",
                    names[i], sales[i, 0], sales[i, 1], sales[i, 2], total[i], average[i]);
            }

            Console.WriteLine(new string('-', 69));
            Console.WriteLine("{0,-15}{1,10}{2,10}{3,10}",
                "Lowest Sales", lowest[0], lowest[1], lowest[2]);

            Console.WriteLine();
            Console.WriteLine("Highest total sales: " + names[topIndex] +
                              " (Rs. " + total[topIndex] + ")");

            Console.ReadKey();
        }
    }
}