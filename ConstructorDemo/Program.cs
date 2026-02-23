namespace ConstructorDemo
{
    public class Program
    {
        static void Main(string[] args)
        {
            ConstructorClass constructorClass = new ConstructorClass("Constructor Class" , "Parameterise Constructor");
            ConstructorClass constructorClass1 = new ConstructorClass(20, 100);
            constructorClass.NormalMethod();
            Console.WriteLine();

            //static Constructor --> 
            // hm static constructor ko access karne ke liye class ka object nahi banata hai.
            StaticConstructor.staticMethod();
            
        }
    }
}
