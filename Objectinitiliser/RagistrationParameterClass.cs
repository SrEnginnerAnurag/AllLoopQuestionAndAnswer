using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objectinitiliser
{
    public class RagistrationParameterClass
    {
        // We give the parameter to the another class.  this is the complex type parameter.
        // Now, We give the value in the program.cs ---
        public void ParameteriseMethod(RagistrationPropertiesClass NewName)
        {
            Console.WriteLine($" My Name is --> {NewName.Name} and my Village name is -->{NewName.VillageName}, My phone number is --> {NewName.PhoneNumber}");
        }
    }
}
