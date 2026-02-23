using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeOfClass.PartialDemo
{
    public partial class PratialClass
    {
        /*
         A Partial Class in C# means dividing one class into multiple parts (files), but all parts together make one single class when the program runs. 
          
         A Partial Class allows a single class to be divided into multiple files using the partial keyword.
           All parts are combined into one class at compile time.

          
         Partial Class C# mein ek special type ki class hoti hai, jo aapko ek class ko multiple files mein divide karne ki suvidha deti hai. Matlab, aap ek hi class ko alag-alag files mein likh sakte ho, aur C# compiler in sab files ko merge karke ek complete class banata hai.

         agar new class create karenge same name ka to error dega but adnder akar sahi karn hoga.

        */

        public void PartialMethod1()
        {
            Console.WriteLine("This is the First Partial Method.Class ");
        }
    }

   
    public partial class PratialClass
    {
        public void PartialMethod2()
        {
            Console.WriteLine("This is the Second Partial Method 2 Class.");
            
        }
    }
}
