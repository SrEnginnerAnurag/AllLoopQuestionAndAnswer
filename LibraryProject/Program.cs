using ClassLibrary1;

namespace LibraryProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
           LibraryClass libraryClass = new LibraryClass();
            libraryClass.LibraryMethod("Anurag", "Kanpur", "1234567890", "LibraryClass");
        }
    }
}
