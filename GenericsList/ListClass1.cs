using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsList
{
    public class ListClass1
    {
        public void ListMethod()
        {
            List<int> list = new List<int>() { 8, 6, 10, 7,9 ,5 };
            list.Add(1);
            list.Add(5);
            list.Add(3);
            list.Add(4);
            list.Add(2);
            
            list.Sort();
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }

            List<string> list2 = new List<string>()
            {
                " Anurag Maurya",
                " Rahul Maurya",
                " Rohit Sharma" ,
                " Virat Kohali",
                " Mahendra Singh dhoni"
            };
            list2.Add("Jasprite Bumrah");
            list2.Add("Mohamad Siraj");
            //list2.Sort();
            foreach (string s in list2) 
            {
                Console.WriteLine(s);
            }
        }


        public void ListMethod2()
        {
            List<ModelClass> ModelNewName = new List<ModelClass>()
            {
                new ModelClass
                {   CochingName = " Future Academy " ,
                    HeadName = " PremChandra Maurya ",
                    MonthlyFees =" 48000 Rupees",
                    Address =" Jallalabad Modee "
                },


                new ModelClass
                {   CochingName = " Dristi Academy ",
                    HeadName =" Shubham Jayshwal" ,
                    MonthlyFees = " 1000",
                    Address = " jallalabad"
                }
            };
            //add. data
            ModelNewName.Add(new ModelClass()
            {
                CochingName = "parivartan Academy ",
                HeadName = " Vijay Yadav",
                MonthlyFees = " 600 Rupees",
                Address = " Jakhanian"

            });
            ModelNewName.Add(new ModelClass()
            {
                CochingName = " Sangharsh Academy ",
                HeadName = " Vinod Yadav",
                MonthlyFees = "1000 Rupees",
                Address = " Jakhanian"
            });
            ModelNewName.Add(new ModelClass()
            {
                CochingName = " Climax Academy",
                HeadName = " Amlesh Yadav",
                MonthlyFees = "400 Rupees",
                Address = " Jakhanian"
            });

            // Agar Single data print. 

            var SingleData = ModelNewName[0];
            Console.WriteLine($" Single dataschoolname - {SingleData.CochingName}, --> {SingleData.HeadName}, --> {SingleData.Address}");

            // All Data Print.
            foreach (ModelClass item in ModelNewName)
            {
                Console.WriteLine($" Coching Name --> {item.CochingName}, Coching Head Name --> {item.HeadName}, Coching Fess --> {item.MonthlyFees}, Coching Address  --> {item.Address}");
            }
        }

        public void ListMethod3()
        {
            List<MClass1> SchoolDetails = new List<MClass1>();
            SchoolDetails.Add(new MClass1()
            {
                SchoolName = "G.S Army Public School",
                ManagerName = "Satish Singh",
                PrincipleName = "Ramesh Yadav ",
                MonthlyFees = " 200 rupees",
                Address = " Alipur Mandra"
            });
            SchoolDetails.Add(new MClass1()
            {
                SchoolName = " M.T.D Public school ",
                ManagerName = " Atal Singh",
                PrincipleName = " R.P Singh",
                MonthlyFees = " 180 rupees",
                Address = " Alipur Mandra"
            });
            SchoolDetails.Add(new MClass1()
            {
                SchoolName = " L.R.N.S Inter Collage",
                ManagerName = " Atal Singh",
                PrincipleName = " R.P Singh",
                MonthlyFees = " 200 Rupees",
                Address = " Alipur Mandra"
            });
            SchoolDetails.Add(new MClass1()
            {
                SchoolName = " Sahid Inter Collage ",
                ManagerName = " Vinod Pandey",
                PrincipleName = " Raghwndra Pandey",
                MonthlyFees = " 500 Rupees",
                Address = "Jakhanian"
            });

            foreach (MClass1 DetailsItem in SchoolDetails)
            {
                Console.WriteLine($" School Name --> {DetailsItem.SchoolName}, Manager Name --> {DetailsItem.ManagerName}, Principle Name --> {DetailsItem.PrincipleName}," +
                    $" Monthly Fees is --> {DetailsItem.MonthlyFees}, Address is --> {DetailsItem.Address}");
            }


        }
    }
}
