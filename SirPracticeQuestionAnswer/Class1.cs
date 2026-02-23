using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SirPracticeQuestionAnswer
{
    public class Class1
    {
        /*Q1.) C# Program to Generate Fibonacci Series?
        *    
      <--> Fibonacci Series Kya Hai? -->
        Ans:--> Fibonacci series ek aisi sequence hoti hai jisme har agla number apne pichle do numbers ka sum hota hai.                      Iska pattern kuch is tarah se hota hai:

           0, 1, 1, 2, 3, 5, 8, 13, 21, 34, ...

       * Fibonacci series ka starting point hota hai 0 aur 1, aur har agla number in dono numbers ke sum se aata hai.
        * 
      */
        public void method()
        {
            int n;
            Console.WriteLine("fibonocci seireis generation ");
            Console.Write("Number of terms :  ");
            n = Convert.ToInt32(Console.ReadLine());
            Console.Write(" Fibonocci Seiries : ");
            int a = 0;   // a(starting number for the Fibonacci series)
            int b = 1;  //  b(second starting number)
            int c;      //  c(jo store karega next Fibonacci number)

            Console.Write(a + " " + b + " ");

            for (int i = 2; i < n; i++)
            {                
                c = a + b;
                Console.Write(c + " ");
                a = b;
                b = c;
            }

        }

        //Q2.)  C# Program to Print the Factorial of a Given Number?
        public void method2()
        {
            // 4! = 4*3*2*1 = 24;    (we can print factorial of any number.)
            Console.WriteLine("Enter a number :");
            int number = Convert.ToInt32(Console.ReadLine()); // program.cs number batane ke liye  
            int fact = 1;
            for (int i = number; i >= 1; i--)
            {
                fact = fact * i;
            }
            Console.WriteLine($" Factorial of  {number}  is --> {fact}");
            Console.ReadKey();
        }


        //Q3.) C# Program to Print All the Prime Numbers between 1 to 100? 
        public void method3()
        {
            int i, j, flag;
            Console.WriteLine(" prime number between 1 to 100:");
            for (i = 2; i <= 100; i++)
            {
                flag = 0;
                for (j = 2; j <= i / 2; j++)
                {
                    if (j % i  == 0)
                    {
                        flag = 1;
                        break;
                    }

                }

                if (flag == 0)
                {

                    Console.Write(" {0} ", i);
                }

            }
        }


        // Q4.) C# Program to Find the Largest Prime Factor of a Number?.................




        /* Q5.) C# Program to Check Whether a Given Number is Perfect Number

         <--> Perfect Number Kya Hai? --> 
                                       Ans:->  Perfect Number ek aisa positive integer hota hai jo apne proper divisors (wo divisors jo number ko divide                      karte hain, lekin number khud ko nahi) ke sum ke barabar hota hai.

            Example:

         *) 6 ek Perfect Number hai, kyunki 6 ke divisors hain:
             Proper divisors: 1, 2, 3 (yani 6 ko khud ko chhodein)
             In divisors ka sum: 1 + 2 + 3 = 6, jo ki number 6 ke barabar hai.

         *) 28 bhi ek Perfect Number hai, kyunki iske divisors hain:
             Proper divisors: 1, 2, 4, 7, 14
             In divisors ka sum: 1 + 2 + 4 + 7 + 14 = 28, jo ki number 28 ke barabar hai.
       */
        public void method4()
        {
            int a;
            int sum = 0;
            Console.WriteLine(" Enter a number:");
            int n = Convert.ToInt32(Console.ReadLine()); // n vo number hai jisko run time me likhana hai. 
            for (a = 1; a < n; a++)
            {
                if (n % a == 0)
                {
                    sum = sum + a;
                }
            }
            if (sum == n)
            {
                Console.WriteLine(" This is the Perfect Number.");
            }
            else
            {
                Console.WriteLine(" This is not Perfect Number.");
            }
        }

        /* Q6.) 6. C# Program to Check Armstrong Number? 
         *  What is the Armstrong Number -->
                                           vah number jiska har digit ka cube karke jodane per per vahi number mil jaye us number ko armstrong number kahate hai.
         * Example --> 
                     153 =>  cube of 1 = 1 ,cube of 5 = 125, cube of 3 = 27  -->   1 + 125 + 27 = 153     
                     370 => Cube of 3 = 27, cube of 7 = 343, cube of 0 = 0   -->   27 + 343 + 0 = 370
         */
        public void method5()
        {
            int n;
            int N;
            int c;
            int armSum = 0;
            Console.WriteLine("Enter the number: ");
            n = Convert.ToInt32(Console.ReadLine()); // n vo number hai jisko run time me likhana hai.
            N = n;  // n = 153 or other number 

            while (n > 0)
            {
                c = n % 10; // remainder jo bachega wahi likhayega.
                armSum = (c * c * c) + armSum;
                n = n / 10; // only decimal ke pahle wala number liya jayega.
            }

            if (N == armSum)
            {
                Console.WriteLine("This number is ArmStrong Number.");
            }
            else
            {
                Console.WriteLine("This number is not ArmStrong Number.");
            }
        }

        //Q7.) C# Program to Print Armstrong Number between 1 to 1000?
        public void method6()
        {
            int n;
            int N;
            int sumArm;
            int c;
            for (int i = 1; i <= 1000; i++)
            {
                sumArm = 0;
                n = i;
                N = n;
                while (n > 0)
                {
                    c = n % 10;
                    sumArm = (c * c * c) + sumArm;
                    n = n / 10;
                }

                if (sumArm == N)
                {
                    Console.WriteLine(N);
                }
            }
        }

        //Q8. C# Program to Generate the Sum of N Numbers?
        public void method7()
        {
            int n;
            int sum = 0;
            Console.WriteLine("Enter the number : ");
            n = Convert.ToInt32(Console.ReadLine()); // n vo number hai jisko run time me likhana hai.

            for (int i = 1; i <= n; i++)
            {
                sum = sum + i;
            }
            Console.WriteLine($" Sum of the  the Natural Number between 1 to {n} --> {sum}");
        }

        //Q9. C# Program to Find the Sum of First 50 Natural Numbers using For Loop? 
        public void method8()
        {
            int sum = 0;
            for (int i = 1; i <= 50; i++)
            {
                sum = sum + i;
            }
            Console.WriteLine($" Sum of the First 50 Natural Number   --> {sum}");
        }

        //Q10. C# Program to Find the Factors of the Given Number? 
        public void method9()
        {
            Console.WriteLine(" Enter the Number : ");
            int number = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Factor of the {number} is :");
            for (int i = 1; i <= number; i++)
            {
                if (number % i == 0)
                {
                    Console.Write(i + "*");
                }
            }
        }

        /* Q11. C# Program to Print the Absolute Value of a Number? 
          Absolute value --> 
                        0(Zero) se kisi number tak ki duri in number vah number hi us value ka absolute value kaht.
                              always absolute value diye gaye number ka positive number hi hota hai. 

        Example -->
        Absolute value of a positive number: | 5 | = 5 
        Absolute value of a negative number: |-5 | = 5
        Absolute value of zero: | 0 | = 0 
        */
        public void method11()
        {

            Console.WriteLine(" Enter the number : ");
            double number = Convert.ToDouble(Console.ReadLine());  // ager Absolute Value Decimal mai ho iss loiye double                                                                     ka use hua hai. 

            double absolutevalue = Math.Abs(number);
            Console.WriteLine($" Absolute value of the {number} is : {absolutevalue}");
        }



        //Q12. C# Program to Generate Random Numbers? ............ 






        // 13.C# Program to Check Whether the Given Number is a Amicable Number or Not? 
        /*
          Amicable Number --> 
                        wo Do number jinka gudankhand  ka sum ek dusare ke bara bar ho.
        Example--> 
                   220 aur 284 ek doosre ke amicable numbers hain.
                220 ke divisors: 1, 2, 4, 5, 10, 11, 20, 22, 44, 55, 110 (inka sum = 284).
                284 ke divisors: 1, 2, 4, 71, 142 (inka sum = 220).
         */
        public void method12()
        {
            int num1, num2;
            int sum1 = 0;
            int sum2 = 0;

            Console.WriteLine(" Enter the first number : ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Enter the Second Number : ");
            num2 = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= num1 / 2; i++)
            {
                if (num1 % i == 0)
                {
                    sum1 = sum1 + i;
                }
            }

            for (int j = 1; j <= num2 / 2; j++)
            {
                if (num2 % j == 0)
                {
                    sum2 = sum2 + j;
                }
            }

            if (num1 == sum2 && num2 == sum1)
            {
                Console.WriteLine(" Both Number Are Absolute Number. ");
            }
            else
            {
                Console.WriteLine(" Both Number Are not Absolute Number.");
            }
        }


        //Q14. C# Program to Find Square Root of a Number?
        public void method13()
        {
            Console.WriteLine(" Enter the Number : ");
            double number = Convert.ToDouble(Console.ReadLine()); // Double ka use is liye hua hai ki sqrt decimal me bhi                                                                               aata hai hai. 

            double SqureRootOfNumber = Math.Sqrt(number);
            Console.WriteLine($" Squre Root Of {number} is : {SqureRootOfNumber}");
        }


        //Q15.C# Program to Find the Cube Root of a Number?
        public void method14()
        {
            Console.WriteLine("Enter the Number : ");
            double CubeNumber = Convert.ToDouble(Console.ReadLine());

            double CubeOfNumber = Math.Pow(CubeNumber, 1.0 / 3.0); //Math.Pow(number, 1.0 / 3.0): Iska matlab hai ki jo bhi number aap input de rahe hai. uss number ka Cube root find karne ke liye hum 1/3 power ka use kar Karenge.
            Console.WriteLine($" Cube Root Of {CubeNumber} is : {CubeOfNumber}");
        }


        //Q16.C# Program to Add Two Complex Numbers? 
        /*
         Complex Numbers --> 
            Complex number ek aisa number hota hai jo real part aur imaginary part se bana hota hai.

        Example:   (3+4i)
          3 (real part) hai.
          4i (imaginary part) hai, jahan (i) imaginary unit hai jiska value √-1 hota hai.

         Complex Number ki general form hoti hai:
                (a+bi)
            a real part hota hai.
            b imaginary part hota hai.
            i imaginary unit hota hai. value √-1 hota hai. */
        public void method15()
        {
            // Complax number ko add karne ke liye Complax Keyword ka use hota hai.
            Complex num1 = new Complex(6, 8);
            Complex num2 = new Complex(4, 5);

            Complex Result = Complex.Add(num1, num2);
            Complex Result2 = Complex.Subtract(num1, num2);

            Complex Result3 = Complex.Multiply(num1, num2); // (a+bi)(c+di) = (ac - bd) ,( ad + bc)i 
            /*
               Real part = (ac - bd) =     (6*4 - 8*5) = (24 - 40) = -16
               ImegeneryPart= (ad + bc) =  (6*5 + 8*4) = (30 + 32) = 62
                                            Answer is = (-16 , 62)i
             */

            Complex Result4 = Complex.Divide(num1, num2);
            /*
             (a+bi)        (a + bi)(c - di)      . .
            --------   =   ------------------     .  (i*i = -1)
             (c+di)          (c*c + d*d)

             */
            Console.WriteLine($" Addtion of two Complax number : {Result}");
            Console.WriteLine($" Substraction of two Complax number : {Result2}");
            Console.WriteLine($" Multiplication of two Complax number : {Result3}");
            Console.WriteLine($" Division of two Complax number : {Result4}");

        }


        //Q17.C# Program to Calculate Fractional Power?
        //  Calculate Fractional Power -->
        //                            eska matalb ki hm kisi number per jitana power denge , usko calculate karna hi                                                     Calculate Fractional Power kahate hai. 
        public void method16()
        {
            double mainNumber, PowerOfNUmber;

            Console.WriteLine(" Enter the Number : "); //  wah number jis per power dena hai.
            mainNumber = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Give the fractional power of the number: "); // jitana power dena hai .
            PowerOfNUmber = Convert.ToDouble(Console.ReadLine());

            double result = Math.Pow(mainNumber, PowerOfNUmber);

            Console.WriteLine($"{mainNumber}^{PowerOfNUmber} --> {result}");
        }


        //Q18.C# Program to Calculate Power of Three?
        // bas cube nikalana hai.
        public void method17()
        {
            int num;
            Console.WriteLine("Enter the number: ");
            num = Convert.ToInt32(Console.ReadLine());

            int result = (int)Math.Pow(num, 3);

            Console.WriteLine("Calcution Power of three --> ");
            Console.WriteLine($"{num}^{3} = {result}");
        }




        //Q19.C# Program to Print the Edge Values in Power Function?
        //Q21.C# Program to Find Product of Two Numbers using Recursion?




        //Q22.C# Program to Reverse a Number?
        public void method18()
        {
            Console.WriteLine(" Enter the number : ");
            int number = Convert.ToInt32(Console.ReadLine());

            int reversed = 0;

            while (number != 0)
            {
                int LastDigit = number % 10;  // jitana rermainder bachha wah.
                reversed = reversed * 10 + LastDigit;   //  reverse number milta jayega.
                number = number / 10;   // int liye hai is liye decimal ke bad vala number nahi dekhega.
            }
            Console.WriteLine("Reversed Number: " + reversed);
        }



        //Q 22.C# Program to Generate Register Number Automatically for 100 Students using Static Constructor?
        static int registerNumber = 1000;
        static Class1()
        {
            Console.WriteLine("Generate the Register number 1 to 100 Student is :  ");
            //for (int i = 0; i <= 100; i++)
            //{
            //    Console.WriteLine("Register Number for Student: " + registerNumber);
            //    registerNumber++;
            //}
        }
        public void method19()
        {
            for (int i = 0; i <= 100; i++)  // student ke number ko badane ke liye.
            {
                Console.WriteLine("Register Number for Student: " + registerNumber);
                registerNumber++;  // ragister number ko badane ke liye.
            }
        }


        //Q23.C# Program to Generate the Marksheet of the Student?

        // Simple markseet is created for less data.
        public void StudentMarksSheet()
        {
            string name;
            int rollNumber;
            double percentage;
            string result;

            Console.WriteLine(" Enter the Student Name");
            name = Console.ReadLine();

            Console.WriteLine("Enter the RollNUmber of the Student : ");
            rollNumber = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Marks in Math : ");
            int math = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Marks in Physics : ");
            int physics = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Marks in English : ");
            int English = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Marks in Hindi : ");
            int hindi = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Marks in Chemestry : ");
            int chemestry = Convert.ToInt32(Console.ReadLine());


            // Total marks of Subjects.
            int Totalmarks = math + physics + hindi + English + chemestry;

            // percentage of marks.
            percentage = (double)Totalmarks / 5;

            // Condition of Fail Or Pass.
            if (percentage >= 40)
            {
                result = "Pass";
            }
            else
            {
                result = "Fail";
            }


            //  Generated the MarksSheet Of Student. 
            Console.WriteLine("\n---------- Marksheet ----------");
            Console.WriteLine($"Student Name: {name}");
            Console.WriteLine($"Roll Number: {rollNumber}");

            Console.WriteLine($" Marks in Math : {math}");
            Console.WriteLine($"Marks in Physics : {physics}");
            Console.WriteLine($"Marks in English : {English}");
            Console.WriteLine($"Marks in Hindi : {hindi}");
            Console.WriteLine($"Marks in Chemestry : {chemestry}");


            Console.WriteLine($"Total Marks: {Totalmarks}");
            Console.WriteLine($"Percentage: {percentage}%");
            Console.WriteLine($"Result: {result}");
        }

        // create makseet using the for loop.
        public void StudentMarkSheetDetails()
        {
            string name;
            int rollNumber;
            int[] marks = new int[5];  // Marks for 5 subjects
            int totalMarks;
            double percentage;
            string result;

            Console.WriteLine(" Enter the Student Name");
            name = Console.ReadLine();

            Console.WriteLine("Enter the RollNUmber of the Student : ");
            rollNumber = Convert.ToInt32(Console.ReadLine());

            // Subject and their marks.
            Console.WriteLine("Enter marks for 5 subjects: ");
            for (int a = 0; a < 5; a++)
            {
                Console.WriteLine($"Enter marks for Subject {a + 1}: ");
                marks[a] = Convert.ToInt32(Console.ReadLine());
            }

            // total marks.
            totalMarks = 0;
            for (int i = 0; i < 5; i++)
            {
                totalMarks += marks[i];
            }

            // marks Percentage.
            percentage = (double)totalMarks / 5;
            //Condition Fail And Pass.
            if (percentage >= 40)
            {
                result = "Pass";
            }
            else
            {
                result = "Fail";
            }

            // Created Student MarkSheet .
            Console.WriteLine("\n---------- Marksheet ----------");
            Console.WriteLine($"Student Name: {name}");
            Console.WriteLine($"Roll Number: {rollNumber}");

            // Display subject-wise marks
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Marks in Subject {i + 1}: {marks[i]}");
            }

            Console.WriteLine($"Total Marks: {totalMarks}");
            Console.WriteLine($"Percentage: {percentage}%");
            Console.WriteLine($"Result: {result}");

        }
        /*------------------------------ New  Questions ------------------------------------------------------------*/

        // Q1.C# Program to Get the Local Time.
        public void Question1()
        {
            // current timeAndte Ke liye = dateTime.Now.
            DateTime newdateTime = DateTime.Now;
            Console.WriteLine("Curent Date is : " + newdateTime.ToString("dd / M / yyyy ")); //  For Date. 
            Console.WriteLine("Current time is :  " + newdateTime.ToString("hh:mm:ss")); // For Time.
        }


        //Q2.C# Program to Get the Universal Time.
        public void Question2()
        {
            // Universal Data And Time Ke Liye = DateTime.UtcNow.
            DateTime UniversalDateTime = DateTime.UtcNow;
            Console.WriteLine(" Current Universal Time is : " + UniversalDateTime.ToString("hh-mm-ss"));
            Console.WriteLine("Current Universal Date is : " + UniversalDateTime.ToString("yy/ M/ d"));
        }


        //Q3.C# Program to Display the Date in Various Formats.
        public void Question3()
        {
            // Get the current date
            DateTime currentDate = DateTime.Now;

            // Display the date in various formats
            Console.WriteLine("Default Format: " + currentDate);
            Console.WriteLine("Short Date Format: " + currentDate.ToString("d"));
            Console.WriteLine("Long Date Format: " + currentDate.ToString("D"));
            Console.WriteLine("Full Date/Time Format: " + currentDate.ToString("F"));
            Console.WriteLine("Short Time Format: " + currentDate.ToString("t"));
            Console.WriteLine("Long Time Format: " + currentDate.ToString("T"));
            Console.WriteLine("Custom Date Format (yyyy-MM-dd): " + currentDate.ToString("yyyy-MM-dd"));
            Console.WriteLine("Custom Date Format (MM/dd/yyyy): " + currentDate.ToString("MM/dd/yyyy"));
            Console.WriteLine("Custom Date Format (dd/MM/yyyy): " + currentDate.ToString("dd/MM/yyyy"));
            Console.WriteLine("Day of the Week: " + currentDate.ToString("dddd"));
            Console.WriteLine("Month Name: " + currentDate.ToString("MMMM"));
        }

        //Q4.C# Program to Add Two Dates?
        public void Question4()
        {
            Console.WriteLine(" Give the Date 1 in (dd/MM/YYYY) --> ");
            DateTime FirstDate = Convert.ToDateTime(Console.ReadLine());

            Console.WriteLine("Give the Date2 in (DD/MM/YYYY) --> ");
            DateTime SecondDate = Convert.ToDateTime(Console.ReadLine());

            TimeSpan ADDdate = FirstDate - SecondDate;

            Console.WriteLine($" Dono Dates KE Bich ka difference : {ADDdate.Days} day");
        }

        //Q5.C# Program to Compare Two Dates?
        public void Question5()
        {
            Console.WriteLine(" Enter the First Date (DD/MM/YYYY) --> ");
            DateTime Date1 = Convert.ToDateTime(Console.ReadLine());

            Console.WriteLine("Enter the second Date (DD/MM/YYYY) -->: ");
            DateTime Date2 = Convert.ToDateTime(Console.ReadLine());

            if (Date1 > Date2)
            {
                Console.WriteLine("Date1 is Grater tha Date 2");
            }
            else if (Date2 > Date1)
            {
                Console.WriteLine("Date2 is greater than Date1");
            }
            else
            {
                Console.WriteLine("Date1 = Date2");
            }

        }


        //Q6.C# Program to Check if a Given Year is a Leap Year?
        public void Question6()
        {
            Console.WriteLine(" Enter the year in (YYYY) --> ");
            int year = Convert.ToInt32(Console.ReadLine());

            if (year % 4 == 0 && year % 100 != 0 || (year % 400 == 0))
            {
                Console.WriteLine($" {year} is the Leap Year.");
            }
            else
            {
                Console.WriteLine($"  {year} is not Leap Year.");
            }
        }


        //Q7.C# Program to Convert Days into Years, Months and Days?
        public void Question7()
        {
            Console.WriteLine(" Enter The days  --> ");
            int totalDays = Convert.ToInt32(Console.ReadLine());

            int years = totalDays / 365; // Total days ko 365 se divide karke years nikaalenge
            int remainingDaysAfterYears = totalDays % 365; // Remaining days jo year calculate karne ke baad bache

            int months = remainingDaysAfterYears / 30; // Ab remaining days ko 30 se divide karke months nikaalenge
            int days = remainingDaysAfterYears % 30; // Baaki jo days bache hain, woh directly days mein convert ho                                                                      jayenge.

            Console.WriteLine($"{totalDays} din mein {years} saal, {months} mahine, aur {days} din hain.");

        }

        //Q8.C# Program to Get the DayLight Saving Information?

        //Q9.C# Program to Demonstrate Single Inheritance. { meaning of this Question -->  Single Inheritance ka practical example dena hai, }
        public void Question9()
        {
            // "Demonstrate" --:--> ka matlab hai kisi cheez ko dikhana ya pradarshit karna. Jab aap se kaha jata hai "demonstrate," toh iska matlab hai ki aap us concept, idea, ya process ko actual example ke saath samjhaaye ya dikhaye.

            Console.WriteLine(" is Question me bas inheritance karna hai ek Class ka ko Dosare Class ke Sath inherite karana hai Parent Class Ko Child Class me inherite karana hai.  ");
        }


        //Q10.C# Program to Demonstrate Multilevel Inheritance.?
        public void Question10()
        {
            /*
             *  Multilevel Inheritance ka Matlab:--:-->
                          * Multilevel Inheritance mein ek class, apne parent class se properties aur methods inherit karti hai, aur phir woh apne child class ko inherit karti hai.
                          
                         * Matlab, ek chain ban jaati hai, jisme ek class dusri class ko inherit karti hai, aur woh class apne child class ko inherit karti hai. Is tarah ek hierarchy ban jaati hai.
                         * 
          * Example:
                    Class A (Parent class) -> Class B (Child class of A) -> Class C (Child class of B).
                    Aapko Class C ke through Class A ke methods aur properties ka access milega, kyunki Class C ne B ko inherit kiya hai, aur B ne A ko inherit kiya hai.
             */
        }


        //Q11.C# Program to Demonstrate Hierarchical Inheritance
        public void Question11()
        {
            /*
               Hierarchical Inheritance ka Matlab --> : : : : : : : 
             Hierarchical Inheritance ek inheritance ka type hai jisme ek base class ko multiple derived classes inherit karti hain. Isme ek base class ka code aur features bahut saari derived classes mein share kiye jaate hain.

            Simplified Explanation:

               Ek base class hoti hai jo common properties aur methods define karti hai.
               Multiple derived classes (subclasses) us base class ko inherit karti hain aur apne specific features ko add karti hain.*/
        }

        //Q12.C# Program to Demonstrate Multilevel Inheritance with Virtual Methods { iss question me multiple inheritance karna hai with virtual method }
        public void Question12()
        {

        }

        //Q13.C# Program to Display Cost of a Rectangle Plot Using Inheritance/ 
        public void Question13()
        {

        }
    }

}
