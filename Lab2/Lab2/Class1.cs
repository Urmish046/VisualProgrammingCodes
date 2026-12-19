using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2
{
    class A
    {
        public A()
        {
            Console.WriteLine("This is a default constructor.");
        }

        public A(int x)
        {
            Console.WriteLine("This is para const and its values is: " + x);
        }

        public A(int x, int y)
        {
            Console.WriteLine("This is a 2 param constructor and its values are: " + x + y);

        }

        public void sum(int x, int y)
        {
            int sum = x + y;
            Console.WriteLine("The Sum is: " + sum);
        }

        public void same()
        {
            Console.WriteLine("Hello this is a function");
        }

        //public void same(int x)
        //{
        //    Console.WriteLine("This is para const and its values is: " + x);
        //}

        public void same(double y)
        {
            Console.WriteLine("its values is: " + y);
        }
    }

    internal class Class1
    {
        static void Main(string[] args)
        {

            // A obj1 = new A();
            A obj2 = new A(1);
            A obj3 = new A(2, 3);

            obj2.sum(3, 3);
            obj2.same(2.2);
            obj2.same(6);
        }
    }
}


