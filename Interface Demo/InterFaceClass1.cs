using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Demo
{
    public interface InterFaceClass1
    {
        /*
         i) Interface just like a blue print.
         ii)  Interface ke  anter hm jo method banayenge uska body nahi denge. uska boby  use derive class me dete hai.
         iii)  Interface Just Like a abstract Class.
         iv)  Interface likha hua method By Default Public Type hota hai. Isliye hme method ke access modifire ko likhane ki jarurat nahi hai.

         v)  Interface Ko Multiple Inherrite kar sakte hai. matlab ek class me Multiple Interface Inherrite ho sakte hai. Agar usi me Class Ko bi inherrite karna ho tab Sabse pahle Class ko Likhenge. 
         vi)  but Do Class ko inherrite nahi kar Sakte hai.
          
         vii) Interface mein constructor nahi ho sakta, kyunki uska use objects banane ke liye nahi kiya jaa sakta.
         viii) Interface mein fields (variables) nahi ho sakte, kyunki interface ka main purpose methods ke signatures define karna hai, na ki data store karna. 

         there Are two type of the interface 
         1. Implicit Interface --> Abhi tak jitan  kar rahe hai usi implicate interface kahte hai.


         2. Explicite Interface --> jab ek hi name se do alag interface me method banye to usko Child Class me define karna padta hai ki kis interface ka Method  hai.  


         Why abstract class has a constructor but interface doesn’t?  

          Abstract Class ka Constructor  --->  

          Abstract class me hum object directly nahi bana sakte.
          Lekin jab child class ka object banta hai, tab abstract class ka constructor bhi call hota hai.
          Kyun? Kyunki child class ka object banate waqt parent (abstract) class ka part bhi memory me banta hai, aur usko initialize karna padta hai.


          Interface me Constructor Kyun Nahi Hoti -->
          Interface me koi data ya state nahi hoti (pehle C# 8+ me default methods allowed hain, par state nahi).
          Constructor ka kaam hota hai data ko initialize karna, lekin interface me initialize karne layak kuch bhi nahi hai.
          Constructor ka kaam hota hai object ke liye data/state initialize karna. matalab value dena.
          Interface me sirf method signatures hote hain (C# 8+ me default method body aa sakti hai, par variables/state nahi hote).
          Isliye interface me constructor nahi hota.
        */

        void interfacemethod();

        void Explicite();

        
    }
}
