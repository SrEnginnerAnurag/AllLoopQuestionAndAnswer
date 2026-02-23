using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsList
{
    public class ModelClass
    {
        public string CochingName { get; set; }
        public string HeadName { get; set; }
        public string MonthlyFees { get; set; }
        public string Address { get; set; }
    }
    public class MClass1
    {
        public string SchoolName { get; set; }
        public string ManagerName { get; set; }
        public string PrincipleName { get; set; }
        public string MonthlyFees { get; set; }
        public string Address { get; set; }
    }
    public class ComplaxList
    {
        public string Name { get; set; }
        public List<string> PhoneNumber { get; set; }
        public string Address { get; set; }
    }

    public class ComplaxList2
    {
        public string Name { get; set; }
        public List<string> PhoneNumber { get; set; }
        public List<Address> Address { get; set; }
    }
    public class Address
    {
        public string VillageName { get; set; }
        public string District { get; set; }
        public List<string> StateName { get; set; }

    }
}
