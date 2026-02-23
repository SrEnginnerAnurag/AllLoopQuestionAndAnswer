namespace ExtensionMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1 class1 = new Class1();

            class1.Introduction();  
            class1.Normal();
            class1.Secondmethod(); // Calling the second static method
           

        }
    }
}
