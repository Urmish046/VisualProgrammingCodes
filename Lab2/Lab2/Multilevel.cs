//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Lab2
//{
//    class A
//    {
//        public void function(int x)
//        {
//            if (x % 2 == 0)
//            {
//                Console.WriteLine("It is an even number.");
//            }
//            else
//            {
//                Console.WriteLine("It is an odd number.");
//            }
//        }
//    }

//    class B : A
//    {
//        public void function(int y)
//        {

//            if (y > 30)
//            {
//                Console.WriteLine("Hot.");
//            }
//            else if (y > 50)
//            {
//                Console.WriteLine("Very Hot.");
//            }
//            else if(y < 20)
//            {
//                Console.WriteLine("Cold.");
//            }

   
//        }
//    }

//    class C : B
//    {
//        public void function(String s)
//        {
//            if (s == "Monday" || s == "Tuesday" || s == "Wednesday" || s == "Thursday" || s == "Friday")
//            {
//                Console.WriteLine("University is on.");
//            }
//            else
//            {
//                Console.WriteLine("University is off.");
//            }

//            B b = new B();
//            b.function(20);
            
//        }
//    }
//    internal class Multilevel
//    {
//        static void Main(string[] args)
//        {
//           // A a = new A();
//           // B b = new B();
//            C c = new C();

//           // a.function(2);
//           // b.function(90);
//            c.function("Wednesday");

//        }
//    }
//}

////last wali class mey 3 constsrcutors usk uper walon mey sb mey just deault const, main mey just last child ka obj bnao or check main mey jata hey ya nhi jata, main sy default ki value pas kraingy