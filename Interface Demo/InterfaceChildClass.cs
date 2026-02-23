using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Demo
{
    public class InterfaceChildClass : NormalClass, InterFaceClass1, ITerface_Class2
    {
        // Implicite Interface -->
        public void details()
        {
            Console.WriteLine("this property Second Interface  ");
        }

        public void interfacemethod()
        {
            Console.WriteLine(" This is the Interface Class Method and Give the Body in his Child Class");
        }

        public void Secondmethod()
        {
            Console.WriteLine("this property in Second INterface");
        }


        //2. Explicite Interface --> 
        // Ab Yaha batana Padega kiska hai. aur public AccresModifire ko hata denge.
        void InterFaceClass1.Explicite()
        {
            Console.WriteLine(" this the InterFaceClass1 interface method. ");
        }
         void ITerface_Class2.Explicite()
        {
            Console.WriteLine("This is the ITerface_Class2 interface Method.");
        }
    }
}
