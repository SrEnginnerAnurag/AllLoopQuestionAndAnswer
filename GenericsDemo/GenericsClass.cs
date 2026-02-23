using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsDemo
{
    public class GenericsClass<T>
    {
        public void method(T Name, T Villagename, T phonenumber)
        {
            Console.WriteLine($" My Name is - {Name}, And my Village name  is - {Villagename}, My Phone number is {phonenumber}");
        }
    }
}
