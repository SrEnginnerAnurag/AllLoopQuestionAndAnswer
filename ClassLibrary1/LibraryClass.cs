namespace ClassLibrary1
{
    public class LibraryClass
    {
        // Collection of Class is Called Library.
        // Library ko run nahi kiya jata hai.
        // library ka object nahi banaya jata hai.
        // Library ka use hm 1 ya 1 se adhik project me kr skte hai.
        // Library me Program.cs file nahi hoti hai.
        // Library pe Debug laga sakte hai.
        // hm ek hi class me do ya do se adhik library ko use kar sakte hai.


        // Agr property ka class interal hoga to hm us Class ko Dushare project me use nahi kr skte hai.

        // Internal --> Shirf usi project me use kr skte hai.kisi dushare project me nahi use kar skte hai.

        // Namespace -->  {using ClassName}  ye Class ka name hota hai.define karta hai ki project kis Class ka hai.


        // Library ko dushare project me use kare ka syntax--> 

        // 1. Take a ClassLibrary Project. 
        // 2. Uske Ander Class Create KAriye Class hamesha Public hona chahiye. And usme Method Create Kariye.Aur udsme data dijiye jo aapko           dushare project me use krna hai.
        // 3. Uske Bad ClassLibrary Project ko Build kr dijiye.
        // 4. Uske Bad Dushare Project me Jaiye. uss per Right Click krke Add Reference per click kariye.
        // 5. click karne per library ka name show hoga usme tick mark kr dijiye. And aur bhi Project ka name hoga.
        //                 abb use project me Library Add ho gaya.


        public void LibraryMethod(string Name, string VillageName , string PhoneNumber , string ClassName ) 
        {
            Console.WriteLine($"My name is {Name}, And My Village name is {VillageName}, And My phone Number is {PhoneNumber}, And I am Using {ClassName}.");
        }
        
      


    }
}
