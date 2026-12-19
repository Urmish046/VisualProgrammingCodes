//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace InterfacesIndexers
//{

//    public delegate void mydelegate(int a , int b);

//    public class example
//    {
//        public void Sum(int a , int b) {
//            Console.WriteLine("Sum is: " + (a + b));
//        }
//        public void Difference(int a, int b)
//        {
//            Console.WriteLine("Difference is: " + (a - b));
//        }
//    }
//    internal class MultiDelegate
//    {
//        // multicast delegate
//        //1 hi delegate ko 2no functiosn ya jitny marzi functions pass krskty hain
//        static void Main(string[] args)
//        {
//            example obj = new example();
//            mydelegate multicastdelegate = new mydelegate(obj.Sum);
//            multicastdelegate += new mydelegate(obj.Difference);
//            multicastdelegate(40, 10);


//        }
//    }
//}
