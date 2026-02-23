using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeOfClass.SealedClass
{
    public sealed class StudentClass:TeacherClass 
    {
        /*
          A Sealed Class in C# is a class that cannot be inherited by any other class. But it is inherrite to another class.
         
         sealed Class apani property kisi bhi class ko nahi deta hai, but dushare ki property le sakta hai.
         hm isko kisi Class me inherrite nahi kar skte hai. But Dusare Class ko isme inherrite kar sakta hai.
         */

        public void StudentMethod()
        {
            Console.WriteLine("Hello user I am a Sealed Class.");
        }
    }
}
