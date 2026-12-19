using System;

namespace Lab2
{
    internal class problem2
    {
        static void Main(string[] args)
        {
            int[] Array1 = new int[5]; // static array

            Array1 = new int[] { 8, 3, 12, 2, 7 };

            int small = Array1[0];

            //jb hmy size na pta hou array ka tu foreach lagaty hain

            for (int i = 1; i < Array1.Length; i++)
            {
                if (Array1[i] < small)
                {
                    small = Array1[i];
                }
            }

            Console.WriteLine("Smallest number is: " + small);


        }
    }
}