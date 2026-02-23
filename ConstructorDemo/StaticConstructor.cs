using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorDemo
{
    public  class StaticConstructor
    {

        /*
         
          1. Static constructor is used to set the initial value for static variables.
          2. We can not write the any access mordifire with satatic constructor.
          3. By default, static constructor ka access modifier private hota hai.
          4. Static constructor can not parameterise.
          5. The static constructor runs only once in the entire program, no matter how many times you use the class.
          6. We can't inherit or override a static constructor in a child class.
          7. We can not  need to create any object of this class. ye class ke name se hi call ho jata hai.
          8. Ek class mein sirf ek hi static constructor ho sakta hai.
          
         */
        static StaticConstructor()
        {
            Console.WriteLine("this is the static Constructor");
        }


        public static void staticMethod() 
        {
            Console.WriteLine("this is the static method.");
        }

      
    }
}
