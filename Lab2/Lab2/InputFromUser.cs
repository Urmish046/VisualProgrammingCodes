//using System;
//using System.Collections.Generic;
//using System.Text;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace Lab2
//{
//    internal class InputFromUser
//    {
//        static void Main(string[] args)
//        {
//            Console.Write("Enter number of rows: ");
//            int rows = int.Parse(Console.ReadLine());

//            Console.Write("Enter number of columns: ");
//            int cols = int.Parse(Console.ReadLine());

//            int[,] array = new int[rows, cols];
//            int[,] array2 = new int[rows, cols];

//            for (int i = 0; i < rows; i++)
//            {
//                for (int j = 0; j < cols; j++)
//                {
//                    Console.Write($"Enter value for [{i},{j}]: ");
//                    array[i, j] = int.Parse(Console.ReadLine());
//                }
//            }
//            int small = array[0,0];


//            for (int i = 0; i < rows; i++)
//            {
//                for (int j = 0; j < cols; j++) {
//                    if (array[i,j] < small)
//                    {
//                        small= array[i,j];
//                        // array2[i,j] = array[i,j];

//                    }
//                    Console.WriteLine("SMmallest number: " + array[i, j]);



//                }
//            }

            




//        }
//    }
//}
