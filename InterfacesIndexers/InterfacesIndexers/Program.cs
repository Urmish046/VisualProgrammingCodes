//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace InterfacesIndexers
//{

//    public interface Ipayment {
//        void pay(double amount);
//            }

//    public class cashPayment:Ipayment
//    {
//        public void pay(double amount) {
//            Console.WriteLine("This payment is cash and amount is: "+amount);
//        }
//    }

//    public class cardPayment : Ipayment
//    {
//        public void pay(double amount)
//        {
//            Console.WriteLine("This payment is card and amount is: " + amount);
//        }
//    }

//    public class BankPayment: Ipayment
//    {
//        public void pay(double amount)
//        {
//            Console.WriteLine("This payment is bank and amount is: " + amount);
//        }

       
//    }

//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Ipayment obj;
//            obj = new cashPayment();
//            obj.pay(500);

//            obj = new cardPayment();
//            obj.pay(2300);

//            obj = new BankPayment();
//            obj.pay(1234);
           
//        }
//    }
//}
