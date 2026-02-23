using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeOfClass.Abstract_Folder_Demo
{
    public class AbstractDerriveClass : AbstractClassDEMO
    {
        // Vertual Class ko hm implement kare ya nahi  kare koi error nahi dega 
        public override void Virtualmethod(string Name, string address, int age)
        {
            Console.WriteLine("this is the Virtual method.");
        }

        // Abstract method ka implemantation karan jarurri hai.
        public override void AbstractMethod(string Details, string VillageName)
        {
            Console.WriteLine("This is the Derrive Class And Abstract derrive Class method.");
        }

    }
}
