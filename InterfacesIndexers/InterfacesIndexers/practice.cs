using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacesIndexers
{

    public interface Icalculator
    {
         void sum(int a, int b);
    }

    public delegate int mydelegate(int a, int b);

    public class myClass:Icalculator
    {
        public void sum(int a, int b)
        {
            Console.WriteLine("Sum: " + (a + b));
        }
        public int difference(int a, int b)
        {
            return a - b;
        }
    }


    internal class practice
    {
        static void Main(string[] args)
        {
            Icalculator calc;
            calc = new myClass();
            calc.sum(1, 2);
        
            myClass mycls = new myClass();
            mydelegate d = new mydelegate(mycls.difference);
            Console.WriteLine("Difference of two integers is: " + d(20, 9));
        }
    }
}
