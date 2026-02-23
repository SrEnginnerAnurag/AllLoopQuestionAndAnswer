using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConceps.Polymarphism
{
    public class overridingDeriveClass :overrideBaseClass
    {
        //    base Class ko Child Class me inherrite karna hoga.
        // phi program.cs me Child Class ka Object banayege 

        public override void methodoverriding(string EmployeeName, string EmployeeCompanyName, int EmployeeSalry, string EmoployeeAddress)
        {
            Console.WriteLine($"EmployeeName is --> {EmployeeName}, And EmployeeCompanyName is --> {EmployeeCompanyName}, Employee Salray is -->{EmployeeSalry},And EmployeeAddress is --> {EmoployeeAddress}  this is detail of one Employee. ");
        }

        public override void PlayerDetails()
        {
            Console.WriteLine("Player Name is Virat Kohli and his Wife name is Anushaka Sharma.");
        }

        // agar Base class ka normal Method ko child class me same likhe to base class vala method hide ho jata hai,  aur child class vala method call hota hai.
        public void NorrmalMethod()
        {
            Console.WriteLine("This is the Normal Method in The Child Class.");
        }
    }
}
