//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Lab2
//{

//    class A
//    {

//        //public A() {
//        //    Console.WriteLine("This is a parent A");
//        //}

//        public void Method()
//        {
//            Console.WriteLine("This function is of child parent");
//        }
//    }

//    class B : A
//    {
//        //public B() {
//        //    Console.WriteLine("This is a child B");
//        //}

//        public void Method()
//        {
//            Console.WriteLine("This function is of child B");
//        }

//    }

//    class C : A
//    {
//        //public C()
//        //{
//        //    Console.WriteLine("This is a child C");
//        //}

//        public void Method()
//        {
//            Console.WriteLine("This function is of child C.");
//        }


//    }

//    internal class Inheritance
//    {
//        static void Main(string[] args)
//        {
//            C c = new C();
//            B b = new B();

//            c.Method();
//            b.Method();

//        }
//    }
//}
