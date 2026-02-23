 namespace Objectinitiliser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // method First.
            RagistrationPropertiesClass class1 = new RagistrationPropertiesClass();
            class1.Name = " Object intializer";
            class1.VillageName = " Ragoistraction propertyClass";
            class1.PhoneNumber = " 115599775530";
            RagistrationParameterClass class2 = new RagistrationParameterClass();
            class2.ParameteriseMethod(class1);

            Console.WriteLine("------------------------------------------------------------");
            // Second Method. 
            RagistrationPropertiesClass ragistrationPropertiesClass = new RagistrationPropertiesClass()
            {
                Name = " Second Method",
                VillageName = " RagistractionClass",
                PhoneNumber = " 111445566470"
            };
            RagistrationParameterClass ragistrationParameterClass = new RagistrationParameterClass();
            ragistrationParameterClass.ParameteriseMethod(ragistrationPropertiesClass);
            Console.WriteLine("-------------------------------------------------------------------------------------");



            // By Constructor -->
            RagistrationPropertiesClass ragistrationPropertiesClass1 = new RagistrationPropertiesClass()
            {

                Name = " Parivartan Academy",
                VillageName = " Vijay Yadav",
                PhoneNumber = " 500 rupees"
            };
            ByConstructor byConstructor = new ByConstructor(ragistrationPropertiesClass1)
            {
                 //newCochingHeadName = " Anurag Maurya",
                 //   newCochingName = " Rampur Mandra",
                 //   newCochingAddress = " Ghazipur"
            };



        }
    }
    
}
