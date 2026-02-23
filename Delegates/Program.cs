using Microsoft.VisualBasic;
using static Delegates.DelegatesClass;
using static System.Net.Mime.MediaTypeNames;

namespace Delegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            DelegatesClass delegatesClass = new DelegatesClass();

            DelegateCalculate delegateCalculate = delegatesClass.method;
            delegateCalculate(10, 20);
            //Multicast Delegate 
            delegateCalculate += delegatesClass.method2;  // ye dono method ka refrence hold kiya hai issi liye dono ke oparation ko kar rah hai .
            delegateCalculate(50, 30);

            DelegateCalculate delegateCalculate2 = delegatesClass.method2;
            delegateCalculate2(100, 50);


            DelegateString delegateString = delegatesClass.method3;
            delegateString("Hello, this is a string delegate");


            DelegateStringInt delegateStringInt = delegatesClass.method4;
            delegateStringInt("Anurag", 25);

            Delegatefive @delegate = delegatesClass.method5;
            @delegate(1, "Anurag");

        }
    }
}
