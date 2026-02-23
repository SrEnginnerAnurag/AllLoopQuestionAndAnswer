using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeOfClass
{
    public abstract class AbstractClassDEMO
    {
    // An Abstract Class in C# is a class that cannot be directly used to create objects,
        //but it is used as a base (parent) class for other classes.

        // Abstract Class parent Class hota hai.
        // Abstract Class ka body nahi hota hai.
        // Abstract Class ka bhi object nahi banta hai.
        // Abstract Class ke Method ko body uske Child Class me implement kiya jata hai
        // isme 3 type ka method hota hai --> Abstract , vertual, normal Method.
        // we always use the abstract method in Abstract Class.
        // abstract method had not any type of body.
        //abstract class me only one class ka implement hota hai multiple nahi hota hai.

        // abstract class me constructor hota hai. 
        //Abstract class ka object directly nahi ban sakta,lekin indirectly uska constructor derived(child) class ke through call hota hai.Jab tum kisi child class ka object banate ho jo abstract class ko inherit karti hai,to uss time base (abstract) class ka constructor automatically call hota hai —  pehle abstract class ka, fir child class ka.

        public virtual void Virtualmethod(string Name , string address , int age ) 
        {
            Console.WriteLine($"My name is {Name}, Address is {address}, And My Age is {age}");
        }
      
        public abstract void AbstractMethod(string Details, string VillageName);

        public void NormalMethod() 
        {
            Console.WriteLine("This is the Normal Method.");
        }
        protected AbstractClassDEMO()
        {
            Console.WriteLine("this is the Abstract Class Constructor.");   
        }

        // Abstract method me Static Method create kara sakte hai.
        public static void StaticMethod() { }
    }
}
