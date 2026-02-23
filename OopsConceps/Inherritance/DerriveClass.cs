using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConceps.Inherritance
{
    public class DerriveClass : BaseClass
    {

        // what is the OOPs? 
        // o- object , o- oriented , p- programing 
        // oop  provide a clear structure for the programing .
        // there are four pillar is --> Encapasulation, Inheritance, Polymorphism, Abstraction.

        // Encapasulation --> its second name is data hidding , In encapsulation, the varibles of the class will be hidden from another class, variables like the private, and can be accessed only through the methods for properties of their current class. 
        // private member does not execess to one class to another class.only current class.

        // encasulation banane ke liye variables ko private banao.
        private string Name;
        private int Age;
        // data ko insret karne ke liye method banao.
        public void method(string pName, int pAge)
        {
            Name = pName;
            Age = pAge;
            Console.WriteLine($" My Name is --> {pName}, Age is --> {pAge} ");
        }


        public void DerriveShowMyDetails()
        {
            base.ShowMyDetails(18, "Anurag", "Rampur Mandra");
        }



    }

}
