namespace Interface_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // interface ko call karne kae do tahike hota hai.
            // Method 01 -->
          InterfaceChildClass interfaceChildClass = new InterfaceChildClass();
            interfaceChildClass.interfacemethod();
            interfaceChildClass.Secondmethod();
            interfaceChildClass.details();
            interfaceChildClass.NormalClassMethod();


            Console.WriteLine("------------------------------------------------------------------------------------------S");
            // method 02 --> 

            // (Main Interface Name) (othernewname) = new (Interface Child Class)
            InterFaceClass1 First = new InterfaceChildClass();
            First.interfacemethod();
            First.Explicite();

            ITerface_Class2 Second = new InterfaceChildClass();
            Second.details();
            Second.Secondmethod();
            Second.Explicite();

        }
    }
}
