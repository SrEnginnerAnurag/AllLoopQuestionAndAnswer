 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConceps.Polymarphism
{
    public class OverLoading
    {
        /* PolyMorphism --> 
           Polymorphism ka matlab hota hai "many forms" ya "ek cheez ka alag-alag form". C# mein polymorphism ka use tab hota hai jab aap ek hi method ko different tariko se use kar sakte ho, depending on the context ya object.

          there are two type of the polymorphism.

       1. Compile-time Polymorphism (Method Overloading):-  Isme ek hi method ka naam rehta hai, lekin alag-alag parameters type ke saath. Matlab agar method ka naam same ho, to compiler/user decide karega kaunsa version call karna hai, based on the arguments you provide.

        parameter me jo dataType hoga wwah Differnt hona chahiye.
        method ka name to same hai to paahle kaun sa method call hoga uske liye jis method ka parameter ka type difine karenge wahi call hoga.
       */

        public void MethodOverloading(string Name, string CochingName)
        {
            Console.WriteLine($" my name is --> {Name}, And Coching name i8s --> {CochingName}");
        }
        public void MethodOverloading(string SecondName, int Class, string Subject)
        {
            Console.WriteLine($" Second name is -->{SecondName}, I read in Class -->{Class}, My favaurite subject is -->{Subject}");
        }
       
    }
}
