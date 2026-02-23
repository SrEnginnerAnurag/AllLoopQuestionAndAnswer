using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OopsConceps.Encapsulation
{
    internal class AccessMordifier
    {
        /*        
         What is the  Encapsulation  --> 
                Encapsulation in C# ka matlab hai kisi class ke data (fields) aur methods ko ek saath bundle karna aur phir un data ko protect karna, taki unko directly access na kiya ja sake. Iska main goal hai data ko safe rakhna aur unko controlled access dena.      
           Encapsulation ke benefits:--> 

       1. Data Hiding: Encapsulation se hum apne class ke internal details(jaise fields) ko hide kar sakte hain, taki baahar se unko directly    access na kiya ja sake.Ye security ko improve karta hai.

       2. Control Over Data: Hum data ko validate karne ka control rakhte hain.Jaise maine speed ko set karte waqt validation check kiya tha (negative speed nahi honi chahiye).

       3. Easy Maintenance and Flexibility: Agar hume future mein fields ya internal data ko change karna ho, to hum apne methods ko change kar sakte hain bina baaki code ko affect kiye.Isse code maintain karna aasaan ho jata hai.

       4. Improved Code Readability: Encapsulation se code clean aur well-structured hota hai, kyunki hum directly internal data ko manipulate nahi karte. 
        */


        /*
          there are 4 type of access mordifire  
         
       1. public: Yeh modifier kisi bhi class, method, ya variable ko sabhi jagah se accessible banata hai. Matlab, aap isse kisi bhi class ya                                    assembly/Project se access kar sakte hain.

       2. private: Yeh modifier kisi bhi class, method, ya variable ko sirf usi class ke andar accessible banata hai jahan yeh define kiya                                        gaya hai. Matlab, aap isse sirf usi class ke andar use kar sakte hain.

       3. protected: Yeh modifier kisi bhi class, method, ya variable ko us class aur uske derived classes ke andar accessible banata hai.                                        Matlab, aap isse base class aur uske derived classes ke andar use kar sakte hain.
        Protected method ka use base Class ke Derrive Class me hi Access hoga. Aur kahi nahi Access hoga.

       4. internal: Yeh modifier kisi bhi class, method, ya variable ko sirf usi assembly/Project ke andar accessible banata hai jahan yeh                                        define kiya gaya hai. Matlab, aap isse sirf usi project ke andar use kar sakte hain.

         */
    }
}
