//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Runtime.InteropServices;
//using System.Text;
//using System.Threading.Tasks;

//namespace InterfacesIndexers
//{

//    public delegate int mydelegate(int a, int b);

//    public class example
//    {
//        public int sum(int a, int b)
//        {
//            return a + b;
//        }

//        public int difference(int a, int b)
//        {
//            return a - b;
//        }
//    }
//    internal class Delegates
//    {
//        //single... jb hm kisi function ko as a parameter pass krain wo hota hey delegate 

//        //achieve kia kia? is sey hm ney multiple funcs ko call kia using 1 delegate or value hold ki huwi hey code reusability
//        static void Main(string[] args)
//        {

//            example obj = new example();
//            mydelegate s = new mydelegate(obj.sum);
//            mydelegate d = new mydelegate(obj.difference);
//            Console.WriteLine("Sum of two integers is: " + s(44,5));
//            Console.WriteLine("Difference of two integers is: " + d(20, 9));

//        }
//    }
//}
