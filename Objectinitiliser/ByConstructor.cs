using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Objectinitiliser;

namespace Objectinitiliser
{
    public class ByConstructor
    {
        //string CochingName;
        //string HeadName;
        //string MonthlyFees;

        string otherCochingname;
        public string newCochingName { get; set; }
        public string newCochingHeadName { get; set; }
        public string newCochingMonthlyFees { get; set; }

        //public ByConstructor(RagistrationPropertiesClass RagistrationPropertiesClass) 
        //{
        //    CochingName = RagistrationPropertiesClass.Name;
        //    HeadName = RagistrationPropertiesClass.VillageName;
        //    MonthlyFees = RagistrationPropertiesClass.PhoneNumber;

        //    Console.WriteLine($"My Coching Name is _{CochingName}, And my Coching head name is -> {HeadName} And our monthly fees is --> {MonthlyFees}" );



        //}
        public ByConstructor(RagistrationPropertiesClass ragistrationPropertiesConstroctor)
        {
            newCochingName = ragistrationPropertiesConstroctor.Name;
            newCochingHeadName = ragistrationPropertiesConstroctor.VillageName;
            newCochingMonthlyFees = ragistrationPropertiesConstroctor.PhoneNumber;

            Console.WriteLine($" Our new Coching name is --> {newCochingName}, Our new head name is --> {newCochingHeadName}, Our Monthly fees is --> {newCochingMonthlyFees}");
        }



    }

}

    

