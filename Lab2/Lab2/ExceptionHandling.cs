using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2
{
    internal class ExceptionHandling
    {
        static double division(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Division by zero is not allowed.");
            }
            return (double)a / b;
        }
        static void Main(string[] args)
        {
            try
            {
                double result = division(10, -4);
                Console.WriteLine($"Result: {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
