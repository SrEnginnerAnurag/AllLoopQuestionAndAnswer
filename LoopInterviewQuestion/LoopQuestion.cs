using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoopInterviewQuestion
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace LoopQuestionsInterview
    {
        public class LoopQuestion
        {
            // 1. Print numbers from 1 to 10 using a for loop.
            public void Question1() 
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine(i);
                }
            }

            //2.  Print numbers from 10 to 1 in reverse order using a while loop.
            public void Question2()
            {
                for (int i = 10; i >= 1; i--)
                {
                    Console.WriteLine(i);
                }
            }

            //3. Print all even numbers from 1 to 100 using a for loop.
            public void Question3()
            {
                for (int i = 1; i <= 100; i++)
                {
                    if (i % 2 == 0)
                    {
                        Console.WriteLine(i);
                    }
                }
            }

            //4. Print all odd numbers from 1 to 100 using a for loop.
            public void Question4()
            {
                for (int i = 1; i <= 100; i++)
                {
                    if (i % 2 != 0)
                    {
                        Console.WriteLine(i);
                    }
                }
            }

            //5. Find the sum of all even numbers from 1 to 100 using a for loop.
            public void Question5()
            {
                int sum = 0;
                for (int i = 1; i <= 100; i++)
                {
                    if (i % 2 == 0)
                    {
                        sum = sum + i;
                    }
                }
                Console.WriteLine(sum);
            }

            //6. Find the sum of all odd numbers from 1 to 100 using a for loop.
            public void Question6()
            {
                int sum = 0;
                for (int i = 1; i <= 100; i++)
                {
                    if (i % 2 != 0)
                    {
                        sum = sum + i;
                    }
                }
                Console.WriteLine(sum);
            }

            //7. Print the multiplication table of a number using a loop.
            public void Question7()
            {
                int number = 2;
                for (int i = 1; i <= 10; i++)
                {
                    int num = number * i;
                    Console.WriteLine($"2 x {i} = {num}");
                }
            }

            //8. Find the factorial of a number n using a for loop.
            /*
                 Factorial of n = n * (n-1) * (n-2) * ... * 1
               Example:
               5! = 5 × 4 × 3 × 2 × 1 = 120
               4! = 4 × 3 × 2 × 1
            */
            public void Question8()
            {
                Console.WriteLine("Enter a number : "); // ye input lene ke kiye.
                int n = int.Parse(Console.ReadLine()); // ye convert kar rah hai int me.

                int fact = 1;
                for (int i = n; i >= 1; i--)
                {
                    fact = fact * i;
                    Console.Write($"{i} x "); // ye apne se likha hu main code bs upar hai.
                }
                Console.WriteLine($" = {fact}");
                Console.WriteLine($" Factorial of {n} is = {fact}");
            }

            //9. Print the first 10 numbers of the Fibonacci series using a loop.
            public void Question9()
            {
                int n1 = 0, n2 = 1;
                int n3;

                Console.Write(n1 + " " + n2 + " ");
                for (int i = 2; i < 10; ++i)
                {
                    n3 = n1 + n2;
                    Console.Write(n3 + " "); 
                    n1 = n2;
                    n2 = n3;
                }
            }

            //10.  Reverse a number using loops (example: 123 → 321).
            public void Question10()
            {
                Console.WriteLine("Enter Number: ");
                int number = Convert.ToInt32(Console.ReadLine());

                int reverse = 0;

                while (number > 0)
                {
                    int digit = number % 10;
                    reverse = (reverse * 10) + digit;
                    number = number / 10;
                }
                Console.WriteLine($"Reversed Number : {reverse} ");
            }

            //11. Reverse string using loop.
            public void Question11()
            {
                string name = "Anurag";
                for (int i = name.Length - 1; i >= 0; i--)
                {
                    Console.Write(name[i]);
                }
            }


            /*12  Check if a number is palindrome using loops.
              
                 Reverse hone ke baad check karo:
                 Agar original number == reversed number → Palindrome. Warna Not Palindrome.
                 example = 121, 1221
            */

            public void Question12()
            {
                Console.WriteLine("Enter a Number : ");
                int num = int.Parse(Console.ReadLine());
                int temp = num;
                int reverse = 0;
                while (num > 0)
                {
                    int digit = num % 10;
                    reverse = (reverse * 10) + digit;
                    num = num / 10;
                }
                if (temp == reverse)
                {
                    Console.WriteLine($"{temp} is a Palidrome Number.");
                }
                else
                {
                    Console.WriteLine($"{temp} is not a Palidrome Number.");
                }
            }

            //13  Count all prime numbers between 1 and 100 using loops.
            public void Question13()
            {
                for (int i = 2; i <= 100; i++)
                {
                    int a = 0;
                    for (int j = 2; j <= i / 2; j++)
                    {
                        if (i % j == 0)
                        {
                            a = 1;
                            break;
                        }
                    }
                    if (a == 0)
                    {
                        Console.WriteLine("{0}", i);
                    }
                }
            }

            //14  Print all elements of an array using a foreach loop.
            public void Question14()
            {
                string[] Player = { "Rohit", "Virat", "Dhoni" };
                foreach (var item in Player)
                {
                    Console.WriteLine(item);
                }
            }

            //15  Calculate the sum of elements of an array using a loop.
            public void Question15()
            {
                int[] number = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
                int sum = 0;
                foreach (var item in number)
                {
                    sum = sum + item;
                }
                Console.WriteLine(sum);
            }

            //16  Find the maximum element in an array using a loop.
            public void Question16()
            {
                int[] number = { 1, 2, 3, 4, 25, 6, 7, 8, 9, 10 };
                int max = number[0];
                foreach (var item in number)
                {
                    if (item > max)
                    {
                        max = item;
                    }
                }
                Console.WriteLine(max);
            }

            //17  Find the minimum element in an array using a loop. 
            public void Question17()
            {
                int[] number = { 11, 20, 49, 23, 69, 79, 85, 10 };
                int min = number[4];
                foreach (var item in number)
                {
                    if (item < min)
                    {
                        min = item;
                    }
                }
                Console.WriteLine(min);
            }

            //18  Print the array elements in reverse order using a loop.
            public void Question18()
            {
                int[] number = { 1, 2, 4, 25, 6, 7, 8, 10 };
                for (int i = number.Length - 1; i >= 0; i--)
                {
                    Console.Write(number[i] + " ");
                }
            }


            //Q19  “Write a C# program that keeps asking the user to enter a password until they type the correct password. When the correct password is entered, display a welcome message.”
            public void method()
            {
                string password = " ";
                while (password != "anurag")
                {
                    Console.WriteLine("Enter your Password : ");
                    password = Console.ReadLine();
                    if (password != "anurag")
                    {
                        Console.WriteLine("Wrong password. try Again");
                    }
                }
                Console.WriteLine(" Password is Correct, Welcome Anurag");
            }

            public void Question19()
            {

                int num = 0;
                while (num != 1234)
                {
                    Console.WriteLine("Enter a number: ");
                    int check = Convert.ToInt32(Console.ReadLine());

                    if (check != 1234)
                    {
                        Console.WriteLine("Password is wrong. Try Again.");
                    }
                    num = check;
                }
                Console.WriteLine("Password is correct.");
            }


            //Q20: Check if an element exists in an array using a loop.
            // check karan hai ki jo number de rahe ho wah hai iisme hai ki nhi.
            public void Question20()
            {
                int[] Number = { 1, 2, 3, 5, 7, 11, 13, 17, 19 };

                Console.WriteLine("Please Check your Number:  ");
                int checkNumber = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < Number.Length; i++)
                {
                    if (Number[i] == checkNumber)
                    {
                        Console.WriteLine($"Your Number is : {checkNumber} Avaialable in this array.");
                    }
                }
                Console.WriteLine("Sorry! Your number is Not found.");
            }


            //Q21 : Print the squares of numbers from 1 to 50 using a loop.

            public void Question21()
            {
                for (int i = 1; i <= 50; i++)
                {
                    int c = i * i;
                    Console.WriteLine(c);
                }
            }

            // Q22: Print the Square of any Number.
            public void Question22()
            {
                Console.WriteLine("Enter your Number: ");
                int number = Convert.ToInt32(Console.ReadLine());

                int square = number * number;
                Console.WriteLine($"Square of Number {square}");
            }

            // Q23: Print each character of a string on a new line using a loop.
            public void Question23()
            {
                string Name = "Anurag";
                for (int i = 0; i < Name.Length; i++)
                {
                    Console.WriteLine(Name[i]);
                }
            }

            //Q24 :Print  vowels and consonants in the alphabet.
            public void Question24()
            {
                string[] Alphabate = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                Console.WriteLine("Vowels : ");
                foreach (var vowels in Alphabate)
                {
                    if (vowels == "A")
                    {
                        Console.Write(vowels + " , ");
                    }
                    else if (vowels == "E")
                    {
                        Console.Write(vowels + " , ");
                    }
                    else if (vowels == "I")
                    {
                        Console.Write(vowels + " , ");
                    }
                    else if (vowels == "O")
                    {
                        Console.Write(vowels + " , ");
                    }
                    else if (vowels == "U")
                    {
                        Console.WriteLine(vowels);
                    }
                }

                Console.WriteLine();
                Console.WriteLine("Consonant : ");
                foreach (var consonant in Alphabate)
                {
                    if (consonant != "A" && consonant != "E" && consonant != "I" && consonant != "O" && consonant != "U")
                    {
                        Console.Write(consonant + " , ");
                    }
                }

            }

            //Q25 : Reverse a string using a loop.
            public void Question25()
            {
                string Name = "anurag";
                for (int i = Name.Length - 1; i >= 0; i--)
                {
                    Console.Write(Name[i]);
                }
            }

            // Q26 : Count vowels aur consonants in a string using loop.
            public void Question26()
            {
                string Name = "Anurag";
                int Vowel = 0;
                int Consonant = 0;
                for (int i = 0; i < Name.Length; i++)
                {
                    char ch = char.ToLower(Name[i]);

                    if (char.IsLetter(ch)) // sirf alphabets check karenge
                    {
                        if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                        {
                            Vowel++;
                        }
                        else if ((ch >= 'a' && ch <= 'z'))
                        {
                            Consonant++;
                        }
                    }
                }
                Console.WriteLine($"Vowel : {Vowel}");
                Console.WriteLine($"Consonant : {Consonant}");
            }

            // Q27 : Remove all white spaces from a string using loops.
            public void Question27()
            {
                string Name = "My Name Is Anurag Maurya";
                foreach (char ch in Name)
                {
                    if (ch != ' ')
                    {
                        Console.Write(ch);
                    }
                }
            }

            // Q28 : why it is not print 7 after run this program give the solution.
            public void Question28()
            {
                int i = 5;
                Console.WriteLine(++i);
                Console.WriteLine(i++);
            }

            // Q29 :  Print multiplication tables from 1 to 10 using nested loops.
            public void Question29()
            {
                for (int i = 1; i <= 10; i++)
                {
                    for (int j = 1; j <= 10; j++)
                    {
                        int k = i * j;
                        Console.WriteLine($"{i} x {j} = {k}");
                    }
                    Console.WriteLine();
                }
            }

            /* Q30 : Pattern print karo (triangle stars)
                       *
                       **
                       ***
                       **** 
            */
            public void Question30()
            {
                for (int i = 1; i <= 4; i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }

            /* Q31 : Pattern print karo (reverse triangle stars)
                       ****
                       ***
                       **
                       *
            */
            public void Question31() 
            {
                for (int i = 4; i >= 1; i--) 
                {
                    for (int j = 1; j <= i; j++) 
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }

            /*  Q32: Pattern print karo (pyramid)
                   *
                  ***
                 *****
                *******
            */
            public void Question32() 
            {
                for (int i = 1; i <= 10; i++)
                {
                    if (i % 2 != 0) 
                    {
                        // Print spaces
                        for (int space = 1; space <= (10 - i) / 2; space++)
                        {
                            Console.Write(" ");
                        }

                        for (int j = 1; j <= i; j++) 
                        {
                         Console.Write("*");
                        }
                      Console.WriteLine();
                    }
                }
            }

            /* Q33 : Number pattern print karo
              1
              12
              123
              1234
            */
            public void Question33() 
            {
                for (int i = 1; i <= 4; i++) 
                {
                    for (int j = 1; j <= i; j++) 
                    {
                        Console.Write(j);
                    }
                    Console.WriteLine();
                }
            }

            /* Q34 :  Print Floyd’s Triangle.
              1
              2 3
              4 5 6
              7 8 9 10
            */
            public void Question34() 
            {
                int number = 1;
                for (int i = 1; i <= 4; i++) 
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(number + " ");
                        number++;
                    }
                    Console.WriteLine();
                }
            }

            /* Q35 : Print  Diamond Pattern.
                      *
                     ***
                    *****
                   *******
                    *****
                     ***
                      *
            */
            public void Question35() 
            {
                int num = 4;
                for (int i = 0; i <= num; i++) 
                {
                    for (int j = i; j < num; j++ ) 
                    {
                        Console.Write(" ");
                    }

                    for (int j = 1; j <= (2*i - 1); j++) 
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }

                for (int i = num - 1; i >= 1; i-- ) 
                {
                    for (int k = num; k > i; k--  ) 
                    {
                        Console.Write(" ");
                    }

                    for (int k = 1; k <= (2 * i - 1) ; k++)  
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}   


