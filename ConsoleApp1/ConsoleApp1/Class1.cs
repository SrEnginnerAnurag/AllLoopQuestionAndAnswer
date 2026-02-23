using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Class1
    {
        public void method() 
        {
            List<Class2> item = new List<Class2>() 
            {
                 new Class2
                 {
                      Name = "Test",
                       Address = "Rampur Mandra",
                        phonenumber = "677478678"
                 }
            };
            item.Add(new Class2 
            {
                 Name = "Test2",
                  Address = "Alipur Mandra",
                   phonenumber = "907786757"
            });

            foreach (var item2 in item) 
            {
                Console.WriteLine($" my name is --> {item2.Name}, and my address is --> {item2.Address}, And my phone number is --> {item2.phonenumber}");
            }

            Dictionary<int , Class2> result = new Dictionary<int, Class2>() 
            {
                 new Class2 { {1, new  } }
            };
        }
    }
}
