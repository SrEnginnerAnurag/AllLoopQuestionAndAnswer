using TypeOfClass.Abstract_Folder_Demo;
using TypeOfClass.PartialDemo;
using TypeOfClass.SealedClass;
using TypeOfClass.StaticFolder;

namespace TypeOfClass
{
    public class Program
    {
        static void Main(string[] args)
        {

            // sealed Class.
            StudentClass studentClass = new StudentClass();
            studentClass.StudentMethod();
            studentClass.TeacherMethod();
            Console.WriteLine();
                
            // partial Class.
            PratialClass partialClass = new PratialClass();
            partialClass.PartialMethod1();
            partialClass.PartialMethod2();
            Console.WriteLine();

            // satatic Class.
            StaticClass.StaticClassMethod();
            StaticClass.StaticClassMethod("SameName Static constructor");
            StaticClass.StaticClassParameteriseMethod2("Sachin Tendulakar", 52, "Mumbai");
            Console.WriteLine();

            // Abstract Class
            AbstractDerriveClass abstractDerriveClass = new AbstractDerriveClass();
            abstractDerriveClass.Virtualmethod("Anurag Maurya", "Rampur Mandra", 18);
            abstractDerriveClass.AbstractMethod("Abstract Method Example", "Alipur");
            abstractDerriveClass.NormalMethod();
        }
    }
}
