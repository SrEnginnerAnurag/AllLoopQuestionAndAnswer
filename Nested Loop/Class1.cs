using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nested_Loop
{
    public class Class1
    {
        public void method() 
        {
            //for (int i = 1; i <= 5; i++) 
            //{
            //    Console.WriteLine("Anurag Outter");
            //    for (int h = 1; h <= 3; h++) 
            //    {
            //        Console.WriteLine("Maurya Inner ");
            //    }

            //}

            Console.WriteLine("-----------------------------------------");

            for (int g = 1; g <= 4; g++)
            {
                for (int a = 1; a <= 4; a++)
                {
                    Console.Write(" * ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("----------------------------------------");

            for (int h = 1; h <= 3; h++)      // Generate Row 
            {
                for (int a = 1; a <= 5; a++)    // Generate Column 
                {
                    Console.Write(" * ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("-------------------------------------------");
        }

        
    }
}

