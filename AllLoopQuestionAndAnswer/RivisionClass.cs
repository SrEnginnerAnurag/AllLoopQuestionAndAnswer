using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllLoopQuestionAndAnswer
{
    public class RivisionClass
    // class also default internal hota hai.
    {
        /*toppic
        1. what is the variables?
       variables is like a container we can sorted all data in this. 
       ex. int,string,float,double etc
        
        2. what is the Data Type ? 
        data type is a just like a Container we can store the variable.
         int,string,float,double 
         */

        public void method(string Name, int age, string cityname)
        {
            if (cityname == "Ghazipur")
            {
                if (age >= 18)
                {
                    if (Name == " Anurag Maurya")
                    {
                        Console.WriteLine(" Your full Infomation is right to take your D.L");
                    }
                    else
                    {
                        Console.WriteLine(" you will not ge the D.L");
                    }
                }
                else
                {
                    Console.WriteLine("Your age is not valid");
                }
            }
            else
            {
                Console.WriteLine(" your City is not Valid");
            }
        }

        public void Switch()
        {
            int month = 11;
            switch (month)
            {
                case 1:
                    Console.WriteLine("January");
                    break;
                case 2:
                    Console.WriteLine("Febuary");
                    break;
                case 3:
                    Console.WriteLine("March");
                    break;
                case 4:
                    Console.WriteLine("April");
                    break;
                case 5:
                    Console.WriteLine("May");
                    break;
                case 6:
                    Console.WriteLine("June");
                    break;
                case 7:
                    Console.WriteLine("July");
                    break;
                case 8:
                    Console.WriteLine("August");
                    break;
                case 9:
                    Console.WriteLine("September");
                    break;
                case 10:
                    Console.WriteLine("October");
                    break;
                case 11:
                    Console.WriteLine("November");
                    break;
                case 12:
                    Console.WriteLine("December");
                    break;

                default:
                    Console.WriteLine(" months are end");
                    break;

            }
        }

        public void whileloop()
        {
            // 1 to 10 print
            int m = 0;                 // jaha se loop chalana hai.
            while (m <= 10)            // conditions
            {
                Console.WriteLine(m);  // print value.
                m++;                   // increment and decrement.

            }


            Console.WriteLine("------------------");
            // 10 to 1 
            int n = 10;                 // jaha se loop chalana hai.
            while (n >= 0)            // conditions
            {
                Console.WriteLine(n);  // print value.
                n--;                   // increment and decrement.

            }


            Console.WriteLine("------------------");
            // even number print 
            int c = 0;
            while (c <= 10)
            {
                if (c % 2 == 0)
                {
                    Console.WriteLine(c);
                }
                c++;

            }


            Console.WriteLine("------------------");
            // odd number print 
            int d = 0;
            while (d <= 10)
            {
                if (d % 2 != 0)
                {
                    Console.WriteLine(d);
                }
                d++;
            }


            Console.WriteLine("------------------");
            // add 1 to 10 number 
            int sum = 0;  // sum  0 se shuru hoga
            int i = 1;    // i  1 se start hoga

            while (i <= 10)
            {
                sum += i;  // Har bar i ko sum mein add karenge
                i++;       // i ko badayega 
            }
            Console.WriteLine(sum);


            Console.WriteLine("----------------------------");
            // add even number  
            int add = 0;
            int b = 1;
            while (b <= 10)
            {
                if (b % 2 == 0)
                {
                    add += b;
                }
                b++;
            }
            Console.WriteLine(add);


            Console.WriteLine("------------------");
            // add odd number 
            int add2 = 0;
            int g = 1;
            while (g <= 10)
            {
                if (g % 2 != 0)
                {
                    add2 += g;
                }
                g++;
            }
            Console.WriteLine(add2);

            Console.WriteLine("------------------");

        }

        // Break And Continue 
        public void BreakContinue()
        {
            for (int i = 0; i <= 10; i++)
            {
                if (i == 4)
                {
                    break;
                }
                Console.WriteLine(i);
            }
            Console.WriteLine("------------------");


            for (int i = 0; i <= 10; i++)
            {
                if (i == 4)
                {
                    continue;
                }
                Console.WriteLine(i);
            }

            Console.WriteLine("------------------");
             
            // 1 to 100 tak print karo but o nahi print hoga jo 10 se divisible ho.
            for (int m = 1; m <= 100; m++) 
            {
                if (m % 10 == 0)   
                {
                    Console.WriteLine("Anurag");
                    continue;
                }
                Console.WriteLine(m);
            }
            // 1 se loop ko start karo aur infinite tak le Chalo 

            for (int m = 1; m >= -1; m++) 
            { 
                Console.WriteLine(m); 
            }
          
        }

        //Q3.) C# Program to Print All the Prime Numbers between 1 to 100? 
        public void method3()
        {
            int i, j, flag;
            Console.WriteLine(" prime number between 1 to 100:");
            for (i = 2; i <= 100; i++)
            {
                flag = 0;
                for (j = 2; j <= i / 2; j++)
                {
                    if (i % j == 0)
                    {
                        flag = 1;
                        break;
                    }

                }

                if (flag == 0)
                {

                    Console.Write(" {0} ", i);
                }

            }
        }

        //Q4 .  500 se 1000 tak ke even number print karana hai. aur 500 . 600 . 700 . 800 . 900 . 1000 ko print nahi karna hai.
        public void method4()
        {
            for (int i = 500; i <= 1000; i++)
            {
                if (i % 2 == 0)
                {
                    if (i % 100 == 0)
                    {
                        //Console.WriteLine();
                        continue;
                    }
                    Console.WriteLine(i);
                }
            }
        }
    }
}
