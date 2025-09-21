using System.Text;

namespace AP2.II.W2022.A1_2Console
{
    // delegate for A1d
    delegate int Function<T>(T m1, T m2);

    internal class Program
    {

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("AP2 I - Winter 2015 - Aufgabe 3 \n");
            Console.ForegroundColor = ConsoleColor.Gray;

            // A1a ------------------------------------------------------------
            PrintAufgabe("Aufgabe 1. a)");

            Raum[] raumArray = GenerateRandomArray<Raum>();
            Console.WriteLine("Random RaumArray\n-----------------------");
            PrintArrayToConsole(raumArray);

            sort(raumArray);
            Console.WriteLine("Sort RaumArray\n-----------------------");
            PrintArrayToConsole(raumArray);


            // A1b ------------------------------------------------------------
            Console.ForegroundColor = ConsoleColor.Green;
            PrintAufgabe("Aufgabe 1. b)");
            Console.ForegroundColor = ConsoleColor.Gray;

            Mitarbeiter m1 = new();
            Mitarbeiter m2 = new();

            int mVergleich = vergleicheMitarbeiter(m1, m2);
            Console.WriteLine($"m1: {m1} | m2: {m2} | vergleich = {mVergleich}");

            mVergleich = vergleicheMitarbeiter(m1, m1);
            Console.WriteLine($"m1: {m1} | m2: {m1} | vergleich = {mVergleich}");

            mVergleich = vergleicheMitarbeiter(m2, m1);
            Console.WriteLine($"m1: {m2} | m2: {m1} | vergleich = {mVergleich}");


            // A1d ------------------------------------------------------------
            PrintAufgabe("Aufgabe 1. d)");

            Function<Mitarbeiter> f = vergleicheMitarbeiter;
            Console.WriteLine($"Function f test: ");
            Console.WriteLine($"m1: {m1} | m2: {m2} | f = {f(m1, m2)}");

            Liste<Mitarbeiter> liste = new();
            liste.AddArray(GenerateRandomArray<Mitarbeiter>());

            Console.WriteLine("\nRandom MitarbeiterListe\n-----------------------");
            PrintArrayToConsole(liste.ToArray());

            sort(liste, f);
            Console.WriteLine("\nSort generic MitarbeiterListe\n-----------------------");
            PrintArrayToConsole(liste.ToArray());


            // A2c ------------------------------------------------------------
            PrintAufgabe("Aufgabe 2. c)");

            Umrechnung(7);
            Umrechnung(11);


            Console.WriteLine("\n\nPress [ENTER] to exit...");
            Console.ReadLine();
        }

        

        // Aufgabe 1. a)
        public static void sort(Raum[] raeume)
        {
            for (int i = 0;  i < raeume.Length - 1; i++)
            {
                Raum min = raeume[i];

                for (int r = i; r < raeume.Length; r++)
                {
                    Raum current = raeume[r];

                    if (current.GetBelegung() < min.GetBelegung())
                    {
                        raeume[i] = current;
                        raeume[r] = min;
                        min = current;
                    }
                }
            }
        }
        
        // Aufgabe 1. d)
        public static void sort<T>(Liste<T> liste, Function<T> f)
        {
            for (int i = 0; i < liste.Size(); i++)
            {
                T min = liste.Get(i);

                for (int r = i; r < liste.Size(); r++)
                {
                    T current = liste.Get(r);

                    if (f(current, min) < 0)
                    {
                        liste.Set(i, current);
                        liste.Set(r, min);
                        min = current;
                    }
                }
            }
        }


        // Aufgabe 1. b)
        public static int vergleicheMitarbeiter(Mitarbeiter m1, Mitarbeiter m2)
        {
            if (m1.getGehalt() == m2.getGehalt())
            {
                return 0;
            }
            else if (m1.getGehalt() > m2.getGehalt())
            {
                return 1;
            }
            return -1;
        }

        // Aufgabe 2. c)
        public static void Umrechnung(int dezimalzahl)
        {
            int d = dezimalzahl;
            string result = "";

            while (d > 0)
            {
                int rest = d % 2;
                result = rest + result;
                d = d / 2;
            }

            Console.WriteLine($"Umrechnung von dezimal {dezimalzahl} zu binär: {result}");
        }


        // helpers ----------------------------------------------------------------------------------
        private static T[] GenerateRandomArray<T>() where T : new()
        {
            T[] tArray = new T[10];
            for (int i = 0; i < tArray.Length; i++)
            {
                tArray[i] = new T();
            }

            return tArray;
        }

        private static void PrintArrayToConsole<T>(T[] array)
        {
            Console.WriteLine($"{typeof(T).Name}[{array.Length}]");
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine($"[{i}] {typeof(T).Name}.{array[i]}");
            }
            Console.WriteLine();
        }

        private static void PrintAufgabe(string aufgabe)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{aufgabe}");
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }
}
