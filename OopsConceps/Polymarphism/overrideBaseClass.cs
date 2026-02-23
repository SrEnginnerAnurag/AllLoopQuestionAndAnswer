using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConceps.Polymarphism
{
    public class overrideBaseClass
    {
        /*
         2. Runtime Polymorphism (Method Overriding):-  Isme method ko ek base class mein define kiya jaata hai, aur derived class mein us method ko override kiya jaata hai. Yahaan pe method ka implementation runtime pe decide hota hai, based on object type (base class ka object ya derived class ka object).
        */
        // hamesha eska method virtual hoga.
        public virtual void methodoverriding(string EmployeeName, string EmployeeCompanyName, int EmployeeSalry, string EmoployeeAddress)
        {
            Console.WriteLine($"EmployeeName is --> {EmployeeName}, And EmployeeCompanyName is --> {EmployeeCompanyName}, Employee Salray is -->{EmployeeSalry},And EmployeeAddress is --> {EmoployeeAddress} ");
            // ab iska child class banao. 
        }

        public virtual void PlayerDetails() 
        {
            Console.WriteLine("Player Name is M.S Dhoni, and his Father name is Pan Singh Dhoni, And his Address is Ranchi.  ");
        }


        public void NorrmalMethod() 
        {
            Console.WriteLine("This is the Normal Class.");
        }
    }
}
