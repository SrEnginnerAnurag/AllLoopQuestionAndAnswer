using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionMethod
{
    public static class Second_StaticClass
    {
        public static void Secondmethod(this Class1 class1) 
        {
            Console.WriteLine("This is the Second static Method");
        }
    }
}
