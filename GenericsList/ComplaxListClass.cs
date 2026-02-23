using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsList
{
    public class ComplaxListClass
    {
        public void ComplaxMethod()
        {
            List<ComplaxList> stuentDetails = new List<ComplaxList>();
            stuentDetails.Add(new ComplaxList()
            {
                Name = " Mukesh Ambani",
                PhoneNumber = new List<string> { "9856231478", "8855223366", " 9669633665" },
                Address = " Mumbai"

            });
            stuentDetails.Add(new ComplaxList()
            {
                Name = " Ratan Tata",
                PhoneNumber = new List<string> { "2365654", "654949", "468479" },
                Address = " Swarg{haven}"
            });

            // only one data to run.
            var OnlyOne = stuentDetails[0];
            Console.WriteLine($" My name is {OnlyOne.Name}, my phone number is : {OnlyOne.PhoneNumber[0]} And my address is : {OnlyOne.Address}");


            foreach (ComplaxList item in stuentDetails)
            {

                foreach (string Citem2 in item.PhoneNumber)
                {
                    Console.WriteLine($"{item.Name} --> {Citem2}, --> {item.Address}");
                }
            }

        }

        public void ComplexMethod2()
        {
            List<ComplaxList2> ComDetails = new List<ComplaxList2>()
            {
                new ComplaxList2()
                {
                    Name = " Pawan Singh",
                    PhoneNumber = new List<string>{"111", "222" ,"333" },
                    Address = new List<Address>{ new Address { VillageName = "Rampur Mandra", District = " Ghazipur",  StateName = new List<string> { " Up", "Mp", "Delhi"} } },

                },
                new ComplaxList2()
                {
                    Name = " Praveen Panday",
                    PhoneNumber = new List<string> { "2468","486479"},
                    Address = new List<Address>{ new Address { VillageName =" Alipur Mandra", District= "Azamgargh ", StateName = new List<string> { " Bihar", "madhya Predesh", "Lucknow"} }}

                }
            };
            ComDetails.Add(new ComplaxList2
            {
                Name = " Anurag Maurya",
                PhoneNumber = new List<string> { " 4546", "48755" },
                Address = new List<Address> { new Address { VillageName = " Rampur Mandra", District = " Ghazipur ", StateName = new List<string> { " Gujrat", "Maharastra", "TamilNadu" } } }

            });

            var SingleData = ComDetails[0];
            {
                Console.WriteLine($"My name is --> {SingleData.Name}, my phone number is -->{SingleData.PhoneNumber[0]},{SingleData.PhoneNumber[1]}, {SingleData.PhoneNumber[1]}");
                foreach (Address singleItem in SingleData.Address)
                {
                    Console.WriteLine($"And my Address is --> {singleItem.VillageName},{singleItem.District}, {singleItem.StateName[0]}");
                }
            }

            foreach (ComplaxList2 Item in ComDetails)
            {
                foreach (string phone in Item.PhoneNumber)
                {
                    foreach (Address Add in Item.Address)
                    {
                        Console.WriteLine($" My name is -->{Item.Name}, And Phone name is --> {phone},   And My Address is --> {Add.VillageName},{Add.District}");
                        foreach (string state in Add.StateName)
                        {
                            Console.WriteLine($" my State name is : {state}");

                        }
                    }
                }
            }

        }

    }
}
