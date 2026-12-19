using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2
{
    internal class DateTimeClass
    {
        static void Main(string[] args)
        {
            DateTime dt = new DateTime(2021, 8, 27, 8, 48, 55);
            Console.WriteLine(dt.ToString());
            Console.WriteLine("{0}", dt);

        }
    }
}
