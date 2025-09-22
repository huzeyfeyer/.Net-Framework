// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Geef een string in: ");
        string input = Console.ReadLine();

        Console.WriteLine("\nKies een methode;");
        Console.WriteLine("1. For-loop");
        Console.WriteLine("2. While-loop");
        Console.WriteLine("3. Do-while-loop");
        Console.WriteLine("4. Recursie");

        Console.WriteLine("\n Uw keuze: ");
        string keuze = Console.ReadLine();

        switch (keuze)
        {
            case "1":
                Console.WriteLine("\nFor-loop resultaat: " + ReverseFor(input));
                break;

            case "2":
                Console.WriteLine("\nWhile-loop resultaat: " + ReverseWhile(input));
                break;

            case "3":
                Console.WriteLine("\nDo=wile resultaat: " + ReverseDoWhile(input));
                break;

            case "4":
                Console.WriteLine("\nRecusie resultaat: " + ReverseRecursie(input));
                break;

            default:
                Console.WriteLine("Ongeldige keuze.");
                break;
        }


        // Methode 1: For-loop
        static string ReverseFor(string s)
        {
            string result = "";
            for (int i = s.Length - 1; i >= 0; i--)
            {
                result += s[i];
            }
            return result;
        }

        // Methode 2: While-loop
        static string ReverseWhile(string s)
        {
            string result = "";
            int i = s.Length - 1;
            while (i >= 0)
            {
                result += s[i];
                i--;
            }
            return result;
        }

        // Methode 3: Do-while-loop
        static string ReverseDoWhile(string s)
        {
            string result = "";
            int i = s.Length - 1;
            if (s.Length == 0) return result; // Handle empty string case
            do
            {
                result += s[i];
                i--;
            } while (i >= 0);
            return result;
        }

        // Methode 4: Recursie
        static string ReverseRecursie(string s)
        {
            if (s.Length == 0) return "";
            return s[s.Length - 1] + ReverseRecursie(s.Substring(0, s.Length - 1));
        }


    }


}
