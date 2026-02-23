using ClassLibrary1;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            StudentClass studentClass = new StudentClass();
             studentClass.method("Ram","Main Class Method");


            LibraryClass libraryClass = new LibraryClass();
            libraryClass.LibraryMethod("Anurag", "Kanpur", "1234567890", "LibraryClass");
        }
    }
}
