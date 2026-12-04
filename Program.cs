namespace DSA_Activity_10._1__Cabasal__Ashton_Lysander_
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace SetOperations
    {
        internal class Program
        {
            // Reads a whole number >= 1 from the user; keeps asking until valid.
            static int ReadNumber(string prompt)
            {
                int value;
                Console.Write(prompt);
                while (!int.TryParse(Console.ReadLine(), out value) || value < 1)
                {
                    Console.Write("Invalid input. Enter a whole number (1 or higher): ");
                }
                return value;
            }

            // Prints a set like {2, 4, 6}. OrderBy is only for display; the HashSet itself stays unordered.
            static void Show(string label, HashSet<int> set)
            {
                Console.WriteLine($"{label}: {{{string.Join(", ", set.OrderBy(x => x))}}}");
            }

            static void Main(string[] args)
            {
                int n1 = ReadNumber("Enter first number: ");
                int n2 = ReadNumber("Enter second number: ");

                while (n2 == n1)
                {
                    Console.WriteLine("The two numbers must be different.");
                    n2 = ReadNumber("Enter second number: ");
                }

                Random rnd = new Random();
                HashSet<int> setA = new HashSet<int>();
                HashSet<int> setB = new HashSet<int>();

                // Add random 0-9 numbers n1 / n2 times. Duplicates are ignored by the HashSet,
                // so a set can end up with fewer than n elements.
                for (int i = 0; i < n1; i++) setA.Add(rnd.Next(0, 10));
                for (int i = 0; i < n2; i++) setB.Add(rnd.Next(0, 10));

                Show("Set A", setA);
                Show("Set B", setB);

                int choice;
                do
                {
                    Console.WriteLine("\n--CHOOSE OPERATION--");
                    Console.WriteLine("[1] Union");
                    Console.WriteLine("[2] Intersection");
                    Console.WriteLine("[3] Difference");
                    Console.WriteLine("[4] Symmetric Difference");
                    Console.WriteLine("[5] Exit");
                    Console.Write("Enter your choice: ");

                    if (!int.TryParse(Console.ReadLine(), out choice))
                    {
                        choice = 0; // not a number -> falls to default
                    }

                    // IMPORTANT: UnionWith/IntersectWith/etc. MODIFY the set they are called on.
                    // Work on a copy so Set A and Set B stay intact for the next operation.
                    HashSet<int> result = new HashSet<int>(setA);

                    switch (choice)
                    {
                        case 1:
                            result.UnionWith(setB);
                            Show("A U B", result);
                            break;
                        case 2:
                            result.IntersectWith(setB);
                            Show("A ∩ B", result);
                            break;
                        case 3:
                            result.ExceptWith(setB);
                            Show("A - B", result);
                            break;
                        case 4:
                            result.SymmetricExceptWith(setB);
                            Show("A Δ B", result);
                            break;
                        case 5:
                            Console.WriteLine("Program ended.");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Enter a number from 1 to 5.");
                            break;
                    }
                } while (choice != 5);
            }
        }
    }
}