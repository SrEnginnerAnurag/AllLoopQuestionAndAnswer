using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConceps.Inherritance
{
    public class BaseClass    // iss class ko dushare class1 mr inherrite kiya gaya hai.
    {


        // Inheritance --> we give all data of parent( Base) Class to child( Derrive) Class this concept called Inheritance, Symbol of inheritance { : }.
        // Base Class --> which class give the its all data to another class is called base Class.
        // Derrive Class --> which class take all data to another class is called Derrive Class.

        public void method2(string Address, string phoneNumber, string SchoolName)
        {
            Console.WriteLine($" And My address is --> {Address}, My phone number is -->{phoneNumber}, My school name is -->{SchoolName}");
        }

        protected void ShowMyDetails( int age , string Name, string Address) 
        {
            Console.WriteLine($"My name is  {Name}, And My Age is  {age}, Address is {Address}");
        }
    }
}

