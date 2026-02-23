using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoopInterviewQuestion
{
    public class MostImportant
    {
        // 1. Print numbers from 1 to 10 using a for loop.
        public void Question1() 
        {
            for (int i = 0; i <= 10; i++) 
            {
                Console.WriteLine(i);
            }
        }

        //2.  Print numbers from 10 to 1 in reverse order using a while loop.
        public void Question2() 
        {
            for (int i = 10; i >= 1; i--) 
            {
                Console.WriteLine(i);
            }
        }

        //3. Print all even numbers from 1 to 100 using a for loop.
        public void Question3() 
        {
            for (int i = 2; i <= 10; i++) 
            {
                if (i % 2 == 0) 
                {
                    Console.WriteLine(i);
                }
            }
        }

        //4. Print all odd numbers from 1 to 100 using a for loop.
        public void Question4()
        {
            for(int i = 1; i <= 10; i++) 
            {
                if (i % 2 != 0) 
                {
                    Console.WriteLine(i);
                }
            }
        }

        //5. Find the sum of all even numbers from 1 to 100 using a for loop.
        public void Question5() 
        {
            int sum = 0;
            for (int i = 1; i <= 10; i++) 
            {
                if(i % 2 == 0) 
                {
                  sum = sum + i;
                }
            }
                Console.WriteLine(sum);
        }


        //6. Find the sum of all odd numbers from 1 to 100 using a for loop.
        public void Question6() 
        {
            int sum = 0;
            for (int i = 2; i <= 10; i++)
            {
                if (i % 2 != 0) 
                {
                    sum = sum + i;
                }
            }
            Console.WriteLine(sum);
        }

        //7. Print the multiplication table of a number using a loop.
        public void Question7()
        {
            Console.WriteLine("Enter the number of the Table : ");
            int Multyple = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++) 
            {
               int number = Multyple * i;
              Console.WriteLine($"{Multyple} x {i} = {number}");
            }
        }

        //8. Find the factorial of a number n using a for loop.
        /*
             Factorial of n = n * (n-1) * (n-2) * ... * 1
           Example:
           5! = 5 × 4 × 3 × 2 × 1 = 120
           4! = 4 × 3 × 2 × 1
        */
        public void Question8() 
        {
            Console.Write("Enter Number of Factorial : ");
            int Number = Convert.ToInt32((Console.ReadLine()));
            int fact = 1;
            for ( int i = Number; i>= 1; i--) 
            {
                fact = fact * i;
                Console.Write($"{i} x ");
            }
            Console.WriteLine($" = {fact} ");
            Console.WriteLine($"Factirial of {Number} is : {fact} ");
        }


        //9. Print the first 10 numbers of the Fibonacci series using a loop.

        public void Question9() 
        {
            //Console.Write("Enter the Number : ");
            //int number = Convert .ToInt32(Console.ReadLine());
            int n1 = 0, n2 = 1;
            int n3;
            Console.Write(n1 + " " + n2 + " ");
            for (int i = 2; i<= 10; ++i) 
            {
                n3 = n1 + n2;
                Console.Write(n3 + " ");
                n1 = n2;
                n2 = n3;
            }
        }

        //10.  Reverse a number using loops (example: 123 → 321).
        public void Question10() 
        {
            
        }
    }
}
