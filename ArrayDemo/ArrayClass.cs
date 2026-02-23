using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ArrayDemo
{
    public class ArrayClass
    {
        // Array --> Array ia the collection of the same data type.x
        // Index -->  hm jo bhi data dete hai usko kaise access karenge to hm index ka use karte hai.

        public void method() 
        {
            int[] numbers = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 22, 13, 14, 15, 16, 17, 18, 19, 20 };
            Console.WriteLine(numbers.Max());
            Console.WriteLine(numbers.Min());

            foreach (int item in numbers)
            {
                if (item % 2 == 0)
                {
                    Console.WriteLine(item);
                }
            }

            Console.WriteLine("---------------------------------------");

            int bsum = 0;   
            foreach (int item2 in numbers)
            {
                if (item2 % 2 == 0)
                {
                    bsum += item2;
                }
            }
             Console.WriteLine(bsum);


            Console.WriteLine("-----------------------");
            int sum = 0;
            foreach (int item2 in numbers)
            {
                if (item2 % 2 == 0)
                {
                    int Numb = item2 * 10;
                    sum += Numb;
                }
            }
            Console.WriteLine(sum);

        }

        // 2D dimenssional Array -->
        public void method2() 
        {
            string[,] Details = new string[3, 3] {

                { "Anurag" , "18 ", "Rampur"},
                {  "Ram " , "12", "Ayodhaya"},
                { "Ansh", "12", "Rampur" }
            };

            int count = 0;
            foreach (var i in Details)
            {
                Console.Write(i + "     " );
                count++;

                // After every 3 items go to next line
                if (count % 3 == 0)
                {
                    Console.WriteLine();

                }
            }

        }

        public void method3() 
        {
            string[,] player = new string[2, 3]
            {
                { "ram" , "Shyam" , "Shatyam"},
                { "Rohan", "Sita", "Geeta"}

            };

            int count = 0;
            foreach (var i in player)
            {
                Console.Write(i + "     ");
                count++;

                // After every 3 items go to next line
                if (count % 3 == 0)
                {
                    Console.WriteLine();

                }
            }
        }

        //  Type of the array --> 
        // 1. Single Dimensional Array
        // eaxample -->
        
        public void method4()
        {
            int[] numbers = new int[5] { 1, 2, 3, 4, 5 };
            Console.WriteLine(numbers[0]);
            Console.WriteLine(numbers[1]);
            Console.WriteLine(numbers[2]);
            Console.WriteLine(numbers[3]);
        }

        // 2. Multidimensional Array
        //  type os the multidimensional array -->  
        // i). Rectangular Array

       public void method5()
        {
         int[,] numbers = new int[3, 3]
         {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
         };
            Console.WriteLine(numbers[1,2]);
        }
       

        // ii). Jagged Array

    }
}
