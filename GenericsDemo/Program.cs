namespace GenericsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            GenericsClass<string> genericsClass = new GenericsClass<string>();
            genericsClass.method(" Anurag Maurya ", " Rampur Mandra", " 7379534526");
            GenericsClass<int> genericsClass1 = new GenericsClass<int>();
            genericsClass1.method(1111, 222, 3333);

            // multiplr Generics Class 
            Console.WriteLine("-------------------------------------");
            //MultipleGenericsClass<string, string, string, int, int> multipleGenericsClass = new MultipleGenericsClass<string, string, string, int, int>();
            //multipleGenericsClass.MultipleMethod(" Amazon", "Mumbai", " Vishal", 15494, 275);
        }
    }
}
