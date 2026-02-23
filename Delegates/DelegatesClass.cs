namespace Delegates
{
    public  class DelegatesClass
    {
        //  Aap ek delegate ke through ek method ko indirectly call kar sakte ho.

        /*
           Delegate ek type-safe function pointer hota hai.
                ➤ Ye kisi method ka reference hold karta hai. 

          Delegate ko aap kisi method ko call karne ke liye use kar sakte ho.
                ➤ Jaise: myDelegate(10, 5); isse method chalta hai.

          Delegate me wo hi method bind hota hai jiska signature match karta ho.
                ➤ Same return type aur same parameters hona chahiye.

          Jo method tum delegate me doge, uska return type same hona chahiye.
                ➤ Jaise: agar delegate void hai, to method bhi void hona chahiye. 

          Delegates ka use karke hm multiple method ko call kar sakte hai but parameter same hona chahiye.
                ➤ Jaise: delegateCalculate += method2; isse dono methods call ho jayenge.

          Delegate mostly events me use hota hai.
                ➤ Jaise: Button click hone par koi method call karna.
          
          Agar Method parameterise hai to delegate me bhi parameter hona chahiye.
                ➤ Jaise: agar method me int a, int b hai to delegate me bhi int a, int b hona chahiye.
          Delegates ka use karke aap kisi method ko as a parameter pass kar sakte ho.
          
         */

        public delegate void DelegateCalculate(int a, int b);
        public void method(int a , int b)
        {
            Console.WriteLine(a+b);
        }

        public void method2(int a, int b)
        {
            Console.WriteLine(a - b);
        }


        public delegate void DelegateString(string Name);
        public void method3(string Name)
        {
            Console.WriteLine(Name);
        }


        public delegate void DelegateStringInt(string Name, int age);
        public void method4(string Name, int age)
        {
            Console.WriteLine($"Name is {Name} and age is {age}");
        }

        public delegate void Delegatefive (int Id, string Name);
        public void method5(int Id , string Name) 
        {
            Console.WriteLine($"This is the Delgate example 5 {Id}: {Name}  ");
        }

    }
}