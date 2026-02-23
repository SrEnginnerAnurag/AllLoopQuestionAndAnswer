using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DictionaryClass
{
    public class DictionaryClass
    {

        // A Dictionary in C# is like a collection of items where each item has a key and a value. It's similar to a real dictionary where you look up a word (key) and get its definition (value).

        // Key:- A unique identifier for each item(like a word).
        // Value:- The information associated with that key(like the definition of the word).
        public void method()
        {
            Dictionary<int, string> Details = new Dictionary<int, string>()
            {
                {1, " Rohit Sharma" },
                {2, " Shubhaman Gill" },
                {3, " Virat Kohli" },
                {4, " Rishab Pant" },
                {5, " Hardik Pandeya" }
            };
            Details.Add(6,  "Ravindra Jadeja");
            Details.Add(7,  "Ravindra Chandra Ashawin");
            Details.Add(8,  "Axer Patel");
            Details.Add(9,  "Bhuneshawar Kumar");
            Details.Add(10, "Mohamad Siraj");
            Details.Add(11, "Jasprit Bumrah");

            Console.WriteLine(Details[3]);

            foreach ( /* var*/ KeyValuePair<int, string> item in Details)
            {
                Console.WriteLine($"{item.Key}. {item.Value}");
            }
        }


        // This is the sorted Dictionary list 
        public void method2()
        {

            SortedDictionary<int, string> Details = new SortedDictionary<int, string>()
            {
                {1, " Rohit Sharma" },
                {2, " Shubhaman Gill" },
                {3, " Virat Kohli" },
                {4, " Rishab Pant" },
                {5, " Hardik Pandeya" }
            };
            Details.Add(6, " Ravindra Jadeja");
            Details.Add(7, " Ravindra Chandra Ashawin");
            Details.Add(8, " Axer Patel");
            Details.Add(9, " Bhuneshawar Kumar");
            Details.Add(10, "Mohamad Siraj");
            Details.Add(11, "Jasprit Bumrah");

            Console.WriteLine(Details[3]);

            foreach ( /* var*/ KeyValuePair<int, string> item in Details)
            {
                Console.WriteLine($"{item.Key}. {item.Value}");
            }
        }


        public void method3()
        {
            Dictionary<int, List<string>> Details2 = new Dictionary<int, List<string>>
            {
                {1, new List<string> {" Rohit Sharma", "Shikhar Dhawan" } },
                {2, new List<string> {" Shubhaman Gill", " Yashawi Jayshawal"}},
                {3, new List<string> {" Virat Kohli"}},
                {4, new List<string> {" Surya Kumar Yadav", " Shreyash iyer"} },
                {5, new List<string> {" Rishab Pant", " Sanju Samsung", "KL Rahul"} }
            };
            Details2.Add(6,  new List<string> { "Hardik Pandaya", " Rinku Singh", " Shivam Dube" });
            Details2.Add(7,  new List<string> { "Ravindra Jadeja", " Axar Patel"  });
            Details2.Add(8,  new List<string> { "Kuldeep Yadav", " Ravi Bishoni", " Yujuvendra Chahal" });
            Details2.Add(9,  new List<string> { "Mohamd Shami", " Mohamad Siraj" });
            Details2.Add(10, new List<string> { "Bhuneshawar Kumar", "Arshdeep Singh" });
            Details2.Add(11, new List<string> { "Jashprit Bumarah" });

            foreach (KeyValuePair<int, List<string>> item2 in Details2)
            {
                foreach (string list in item2.Value)
                {
                    Console.WriteLine($"{item2.Key}. {list}");
                }
            }
        }


        // Model use in this dictonary.
        public void Method4()
        {
            Dictionary<int, ModelClass> Item = new Dictionary<int, ModelClass>()
            {
                {
                  1,
                  new ModelClass()
                  {Name = "Anurag Maurya" , Age = "19", Gender = "Male", Address = "Rampur Mandra"}
                },
                { 2,
                  new ModelClass()
                  {Name = "Arjun Maurya" , Age = "15", Gender = "Male", Address = "Rampur Mandra"}
                },
                { 3,
                  new ModelClass()
                  {Name = "Amit Maurya" , Age = "30", Gender = "Male", Address = "Rampur Mandra"}
                },
                { 4,
                  new ModelClass()
                 {Name = "Ujala Maurya" , Age = "21", Gender = "Female", Address = "Rampur Mandra"}
                }
            };
            Item.Add(5, new ModelClass()
            {
                Name = "Rohan Yadav",
                Age = "23",
                Gender = "Male",
                Address = "Kritsingpur"
            });
            Item.Add(6, new ModelClass()
            {
                Name = "Piyush Yadav",
                Age = "24",
                Gender = "Male",
                Address = "Kritsingpur"
            });

            var first = Item[2];
            Console.WriteLine($"{first.Name} , {first.Age}");

            Console.WriteLine();

            foreach (KeyValuePair<int, ModelClass> res in Item)
            {
                Console.WriteLine($"{res.Key} - Name : {res.Value.Name}, Age : {res.Value.Age}, Gender : {res.Value.Gender}, Address : {res.Value.Address}");
            }
        }
    }
}
