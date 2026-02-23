using OopsConceps.Inherritance;
using OopsConceps.Polymarphism;

namespace OopsConceps
{
    internal class Program
    {
        static void Main(string[] args)
        {

            DerriveClass class1 = new DerriveClass();
            class1.method("Anurag Maurya", 18);
            class1.method2("Rampur Mandra", "158713813", " G.S Army Public School Alipur Mandra ");
            class1.DerriveShowMyDetails();

            OverLoading polymorphism = new OverLoading();
            // aab object banayege aur method call hoga to dicide hoga ki kiss method ka parameter dena hai.
            //polymorphism.MethodOverloading("Arjun maurya ", 6 , "English");
            //polymorphism.MethodOverloading("Anurag Maurya", "Future Academy");

            overridingDeriveClass overridingDeriveClass1 = new overridingDeriveClass();
            overridingDeriveClass1.methodoverriding("Anurag Maurya", "Alphatec And Anvert Software Company",20000, "Rampur Mandra");
            overridingDeriveClass1.PlayerDetails();
            overridingDeriveClass1.NorrmalMethod();


            FullDetailsEmployee employee = new FullDetailsEmployee();
            employee.EmployeeDetail();
            employee.CompanyMethod();
            employee.Family();


            overridingDeriveClass overridingDeriveClass = new overridingDeriveClass();
            overridingDeriveClass.methodoverriding("Ayush Pandey", "Engineer", 25000, "RampurMandra");

        }
    }
}
