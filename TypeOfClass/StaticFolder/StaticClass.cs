using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeOfClass.StaticFolder
{
    public static class StaticClass
    {
        /*
         A Static Class is a class that cannot be instantiated and contains only static members.
           It is mainly used to define common utility methods that can be accessed directly by the class name.

          what is the static Class -->  Static class ek aisi class hoti hai jisme saare members (methods aur variables) static hote hain, aur aap bina object banaye unhe directly class ke naam se access kar sakte ho. we never create the object of the static class.

        
         Why use the Static Class --> Static class ka use tab hota hai jab aapko apne methods ya variables ko globally access karna ho bina object banaye.

         1. Static class me normal member nahi intilize ho sakate hai. Only Static Member  hi intilize hoga.
         2. Static Class me normal Method ka use nahi kar sakte hai, but normal Class me static method ka use kar sakte hai.
         3. Static Class ka object nahi create kiya jata hai.
         4. Static classes ko inherit nahi kiya ja sakta.
         5. Static method ko direct uske name ke sath call kiya jata hai.
         6. hm same name ke do ya do se adhik static method create kar sakte hai.with different parameter ke sath.
         7. Static Class n to inherit hota hai n hi kisi Class ko karta hai.
         8. Static method agar normal Class me ho ya Static Class me ho, Class ke name se hi Call hoga.

         */

        static int a = 100;
        static int b = 200;

        static string FirstName = "Anurag";
        static string LAstName =  "Maurya";

        public static void StaticClassMethod() 
        {
            Console.WriteLine($"My Full Nme is : {FirstName + LAstName}");
            Console.WriteLine($"Addition of Numbers : {a + b}");
        }

        public static void StaticClassMethod(string Intro)
        {
            Console.WriteLine($"this is the second static method with same name. but parameter was changed");
        }

        public static void StaticClassParameteriseMethod2( string name , int age , string address)
        {
            Console.WriteLine($"My Name is {name}, My Address is : {address}, And My age is : {age}");
        }
    }
}
