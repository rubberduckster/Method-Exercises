using System.ComponentModel.Design;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml.Linq;

namespace Method_exercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Assignment 7
            bool isRunning = true;

            do
            {
                Console.Clear();
                Console.WriteLine(Menu());
                Console.Write("Input: ");
                int userInput = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("");
                Console.Clear();

                switch (userInput)
                {
                    case 1:
                        //Assignment 1
                        Console.WriteLine("Assignment 1");
                        Console.WriteLine(HelloWorld() + "\n");
                        break;

                    case 2:
                        //Assignment 2
                        Console.WriteLine("Assignment 2");
                        Console.Write("Type something: ");
                        string input = Console.ReadLine();
                        UserInput("You typed: " + input + "\n");
                        break;

                    case 3:
                        //Assignment 3
                        string message = "";
                        Action<int, int, int> operation = null;

                        Console.WriteLine("Pick what type of math equation you wanna work with.\n1. Addition\n2. Subtraction\n3. Multiplication\n4. Division");
                        Console.Write("Input: ");
                        int choice = Convert.ToInt32(Console.ReadLine());

                        switch (choice)
                        {
                            case 1:
                                message = "\nType 3 numbers and get the sum";
                                operation = Sum;
                                break;
                            case 2:
                                message = "\nType 3 numbers and get the subtraction result";
                                operation = Subtraction;
                                break;
                            case 3:
                                message = "\nType 3 numbers and get the multiplication result";
                                operation = Multiplication;
                                break;
                            case 4:
                                message = "\nType 3 numbers and get sum of 2 divided with the 3rd result";
                                operation = SumNDivide;
                                break;
                            default:
                                Console.WriteLine("\nInvalid choice!");
                                return;
                        }

                        Console.WriteLine(message);

                        Console.Write("1st number: ");
                        int one = Convert.ToInt32(Console.ReadLine());
                        Console.Write("2nd number: ");
                        int two = Convert.ToInt32(Console.ReadLine());
                        Console.Write("3rd number: ");
                        int three = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Result: ");

                        operation(one, two, three);
                        Console.WriteLine("");
                        break;

                    case 4:
                        //Assignment 4
                        Console.WriteLine("Give your age and name");
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Age: ");
                        int age = Convert.ToInt32(Console.ReadLine());
                        AgeCheck(name, age);
                        break;

                    case 5:
                        //Assignment 5
                        Console.WriteLine("Write words seperated my commas");
                        Console.Write("Input: ");
                        string values = Console.ReadLine();

                        Splitter(values);
                        break;

                    case 6:
                        //Assignment 6
                        int tries = 0;
                        int number = RandomNumber();
                        Console.WriteLine("Guess the number in 5 tries!");

                        do
                        {
                            Console.Write("Input: ");
                            int guess = Convert.ToInt32(Console.ReadLine());
                            if (isCorrect(number, guess))
                            {
                                break;
                            }
                            else
                            {
                                tries++;
                                if (tries < 5)
                                {
                                    HighOrLow(number, guess);
                                }
                            }
                        } while (tries < 5);

                        if (tries == 5)
                        {
                            Console.WriteLine("\nYou used up all your tries.");
                            Console.WriteLine($"The number was {number}\n");
                        }
                        break;

                    case 0:
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid input");
                        break;
                }

                if (!isRunning) break;

                Console.WriteLine("Return to menu? [Y/N])");
                string retry;

                do
                {
                    Console.Write("Input: ");
                    retry = Console.ReadLine().Trim().ToLower();

                    if (retry != "y" && retry != "n")
                    {
                        Console.WriteLine("Invalid input, please type Y or N.");
                    }
                } while (retry != "y" && retry != "n");

                if (retry == "n")
                {
                    isRunning = false;
                }

            } while (isRunning);

            //Assignment 1
            static string HelloWorld()
            {
                return "Hello World!";
            }

            //Assignment 2
            void UserInput(string input)
            { 
                Console.WriteLine(input);
            }

            //Assignment 3
            void Sum(int one, int two, int three)
            {
                int result = one + two + three;
                Console.WriteLine(result);
            }

            void Subtraction(int one, int two, int three)
            {
                int result = one - two - three;
                Console.WriteLine(result);
            }

            void Multiplication(int one, int two, int three)
            {
                int result = one * two * three;
                Console.WriteLine(result);
            }

            void SumNDivide(int one, int two, int three)
            {
                int result = (one + two) / three;
                Console.WriteLine(result);
            }

            //Assignment 4
            void AgeCheck(string name, int age)
            {
                Console.Write(name + ", ");

                if (age <= 1)
                {
                    Console.WriteLine("You're a newborn.\n");
                }
                else if (age >= 2 && age <= 3)
                {
                    Console.WriteLine("You're in daycare.\n");
                }
                else if (age >= 4 && age <= 5)
                {
                    Console.WriteLine("You're in kindergarden.\n");
                }
                else if (age >= 6 && age <= 18)
                {
                    Console.WriteLine("You're in school.\n");
                }
                else if (age >= 19)
                {
                    Console.WriteLine("Now life is getting serious.\n");
                }
            }

            //Assignment 5
            void Splitter(string values)
            {
                string[] items = values.Split(',').Select(s => s.Trim()).ToArray();

                foreach (string item in items)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine("");
            }

            //Assignment 6
            int RandomNumber()
            {
                Random rnd = new Random();
                int number = rnd.Next(1, 25);

                return number;
            }

            bool isCorrect(int number, int guess)
            {
                if (number == guess)
                {
                    Console.WriteLine("\nYou guessed correct!\n");
                    return true;
                }
                return false;
            }

            void HighOrLow(int number, int guess)
            {
                if (number > guess)
                {
                    Console.WriteLine("The number is higher.");
                }
                if (number < guess)
                {
                    Console.WriteLine("The number is lower.");
                }
            }

            //Assignemnt 7
            string Menu()
            {
                return "\nChoose an assignment to view\n\n1. Hello world\n2. Parrot\n3. Calculator\n4. At your big age?\n5. String splitter\n6. Guess a number\n0. Exit";
            }
        }
    }
}
