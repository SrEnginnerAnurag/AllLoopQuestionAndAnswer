using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Break_And_Continue
{
    public class Class1
    {

        // Break;
        public void method()
        {
            for (int i = 0; i < 20; i++)
            {
                if (i == 10)
                {
                    Console.WriteLine(" code will be stop here.");
                    break;
                }
                Console.WriteLine(i);
            }
            Console.WriteLine("---------------------");


            // Continue; 
            for (int m = 0; m <= 20; m++)
            {
                if (m == 10)
                {
                    Console.WriteLine("Here 10 is missing");
                    continue;
                }
                Console.WriteLine(m);
            }
            Console.WriteLine("---------------------");
        }

        public void method2()
        {
            int i = 0;
            while (i < 20)
            {
                if (i == 15)
                {
                    Console.WriteLine("Code will be break");
                    break;
                }
                i++;
                Console.WriteLine(i);
            }
            Console.WriteLine("---------------------");

        }
        public void method3()
        {
            int g = 0;
            while (g < 20)
            {
                g++;
                if (g == 5)
                {
                    continue;
                }
                Console.WriteLine(g);
            }
        }
        public void method4() 
        {
            string input = "anurag";
            int num = 123456;
            Console.WriteLine(num);
            //char[] arr = input.ToCharArray();
            //Array.Reverse(arr);
            //string output = new string(arr);
            //Console.WriteLine(output);
            for (int i = input.Length - 1; i >= 0; i--) 
            {
                Console.Write(input[i]);
            }
        }
    }
}
