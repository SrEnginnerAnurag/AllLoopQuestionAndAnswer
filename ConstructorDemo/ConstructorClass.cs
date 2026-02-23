using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorDemo
{
    public class ConstructorClass
    {
        /*
          
         i) Constructor is a Special type of method . we can not call , its is automatically by we create the object of any class in           program.cs file.

         ii) Constructor never return anything.
         
         iii) Construcor private member ko intilize karne ke kaam aata hai.

         iv) we can not create object without the Constructor.

         v) Class Name == Constructor Name Same.

        vi) Multiple Constructors (Constructor Overloading): Aap ek hi class mein multiple constructors bana sakte ho, bas unke parameters different hone chahiye.

        vii) hm Class ka jitane baar object create karenge constructor utana baar call hoga.


          Type Of constructor 
        1. Default Constructor --> 
                                  Hm jab bhi class ka object create karte hai to,by default Constructor automatically call ho jata hai.

        2. parameterise Constructor --> 
                                     jab hm Constructor me parameter pass karte hai to, program.cs me class ka object banate time hi constructor ke parametere ke argument ko passs kiya jata hai.

                                   hm ek ya ek se adhi parameterise constructor ko create kar sakte hai but different parameter type ka use karke.
                                   hm jis parameter ke argument ko pass karenge wahi constructor call hoga.
        3. Copy Constructor
        4. Static Constructor --> 
        5. Private Constructor

         */

        //1. Default Constructor --> 
        public ConstructorClass()
        {
            Console.WriteLine("This is the Default Constructor.");
        }


        //2. Parameterise Constructor -->    hm ek ya ek se adhi parameterise constructor ko create kar sakte hai but different parametre ka use karke.
       //  hm jis parameter ke rgument ko pass karenge wahi constructor call hoga.
       // isska use karke hm private member ko value de skate hai
        public ConstructorClass(string Class, string name)
        {
            Console.WriteLine($"I am a {name}, and my Class name is {Class}");
        }

        private  int x;
        private  int y;
        public ConstructorClass(int a, int b)
        {
            x= a; y = b;    
            Console.WriteLine($"addition of private number -> {x + y}");
        }

        public void NormalMethod() 
        {
            
            Console.WriteLine($"this is the Normal Method.");
        }
    }
}
