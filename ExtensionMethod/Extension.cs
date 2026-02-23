using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionMethod
{
    public static class Extension
    {

        // Extension method :-->
        //                     Extension methods ka purpose yeh hai ki hum kisi class ko bina object banaye usme naye  methods add kar                           sakein.
       //                      Extension methods ko static hona padta hai taaki wo directly class ke object ko modify kar sakein bina                        kisi instance ke.
        
        // wo method hota hai jise hm ek static class ke method ko bina us class ka object banaye us us Class ka data , 
        // ek dushare class ka object bana kar us Class ke method ko run karayenge. aur data ko dekhenge.
        // 
        // uske liye jo Stataic Class hai usme Normal Class ko This Keyword Ka use karke usko bulana padehga. phir useke bad Program.cs me kaam hoga . 
        public static void Introduction(this Class1 class1 ) 
        {
            Console.WriteLine("the is the Stataic Class");
        }
    }
}
