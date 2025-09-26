using System;
using System.Collections.Generic;

class Pannenkoek
{
    static void Main()
    {
        Stack<string> pannenkoeken = new Stack<string>();
        bool bezig = true;

        while (bezig)
        {
            Console.WriteLine("\n--- Pannenkoeken Stapel ---");
            Console.WriteLine("1 - Leg een pannenkoek op de stapel");
            Console.WriteLine("2 - Eet de bovenste pannenkoek");
            Console.WriteLine("3 - welke pannenkoek liggen vanboven?");
            Console.WriteLine("4 - Hoeveel pannenkoeken zijn er nog over?");
            Console.WriteLine("0 - Stop");
            Console.Write("Maak je keuze: ");

            string keuze = Console.ReadLine();

            if (keuze == "1")
            {
                Console.Write("Welke pannenkoek leg je erop");
                string soort = Console.ReadLine();
                pannenkoeken.Push(soort);
                Console.WriteLine(soort + " is op de stapel gelegd");
            }
            else if (keuze == "2")
            {
                if (pannenkoeken.Count > 0)
                {
                    string gegeten = pannenkoeken.Pop();
                    Console.WriteLine("Je hebt een " + gegeten + " pannenkoek gegeten");
                }
                else
                {
                    Console.WriteLine("Er zijn geen pannenkoeken meer");
                }
            }
            else if (keuze == "3")
            {
                if (pannenkoeken.Count > 0)
                {
                    Console.WriteLine("Bovenaan ligt een " + pannenkoeken.Peek() + " pannenkoek.");
                }
                else
                {
                    Console.WriteLine("Er zijn geen meer");
                }
            }
            else if (keuze == "4")
            {
                Console.WriteLine("Er zijn nog " + pannenkoeken.Count + " pannenkoeken.");
            }
            else if (keuze == "0")
            {
                bezig = false;
                Console.WriteLine("Eet smakelijk");
            }
            else
            {
                Console.WriteLine("na ah6, probeer opnieuw.");
            }
        }
    }
}
