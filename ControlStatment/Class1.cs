using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlStatment
{
    public  class Class1
    {
        public void Method(int age, string StateName , string DistrictName) 
        {
            if (age <= 18)
            {
                if (StateName == "U.P")
                {
                    if (DistrictName == "Ghazipur")
                    {
                        Console.WriteLine("You are elegible for the voting");
                    }
                    else 
                    {
                        Console.WriteLine("Your district is not Valid ");
                    }
                }
                else 
                {
                    Console.WriteLine("Your State is not Ligle for the Voting ");
                }
            }
            else 
            {
                Console.WriteLine("Your age is not eligible for the voting");
            }
        }
      public void method2()
      {
            string Letter = "aghgghg";
            switch ( Letter)
            {
                case "a":
                case "e":
                case "i":
                case "o":
                case "u":
                    Console.WriteLine("its is vowels");
                    break;
                 default:
                    Console.WriteLine("This is the Constant");
                    break ;
                        
            }
      }
    }
       
}
