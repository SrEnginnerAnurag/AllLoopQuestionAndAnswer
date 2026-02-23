using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class1
    {
        // What is the Oprator? 
        // Ans. Oprator Are used to perform the opration on onprent. we use the symbol : + - * /

        // 1.Arthematic Oprator --> Arithmetic operators are used to perform common mathematical operations.
        // 2.Assignment Oprator --> Assignment operators are used to assign values to variables.
        // 3.Comparision Oprator --> Comparison operators are used to compare two values (or variables).
        // 4.Logical Oprator --> Logical operators are used to determine the logic between variables or values: 


        // Count karne ke liye kitane even number hai.
        public void method()
        {
            int count = 0;
            for (int i = 0; i < 100; i++) 
            {
                if (i % 2== 0) 
                {
                    count++;
                }
            }
            Console.WriteLine(count);
        }


        // Jab differnt case me same result print karana ho to switch Statment 
        public void method2() 
        {
            string letter = "u";
            switch (letter) 
            {
                    case "a":
                    case "e":
                    case "i":
                    case "o":
                    case "u":
                    Console.WriteLine(" Thease are Vowels.");
                    break;
                    default:
                    Console.WriteLine("constant");
                    break; 

            }

            
        }

        //Q.  500 se 1000 tak ke even number print karana hai. aur 500 . 600 . 700 . 800 . 900 . 1000 ko print nahi karna hai.
        public void method3() 
        {
            for ( int i = 500; i<=1000; i++)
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
