namespace krt_03_12_2025ConsoleApp
{
    internal class Program
    {
        //******************
        //Nazwa <funkcji: countPoints>
        //opis: <funkcja zlicza punkty według wytycznych>
        //parametry: <tablica typu int, zawierająca informacje o powtórzeniach liczb w losowaniu>
        //zwracany <typ i opis: zmienna typu int, zawiera zdobte punkty>
        //Autor: <Bartosz Semczuk>
        //******************


        static int countPoints(int[] doubles)
        {
            int scoreOverall = 0;
            for (int i = 0; i < 7; i++)
        {
            if (doubles[i] > 1) { scoreOverall += (doubles[i] * i); }
        }
            return scoreOverall;

        }
        //******************
        //Nazwa <funkcji: <diceRoll>
        //opis: <funkcja wykonuje rzut kostka i przypisuje pseudolosowe wyniki>
        //parametry: <int, liczba rzutów do wykonania>
        //zwracany <typ i opis: tablica int, zawierająca liczbę powtórzeń w losowaniu>
        //Autor: <Bartosz Semczuk
        //******************
        static int diceRoll(int throwCount)
        {
            
            Random random = new Random();
            int[] doubles = new int[7];
            int[] scores = new int[throwCount];
            for (int i = 0; i < throwCount; i++)
            {
                scores[i] = random.Next() % 5 + 1;
                doubles[scores[i]]++;
                Console.WriteLine("Kostka: " + (i + 1) + ": " + scores[i]);
            }
            return countPoints(doubles);
        }

        static void Main(string[] args)
        {
            while (true) { 
                int scoreOverall = 0;

                Console.WriteLine("Ile kostke chcesz rzucić?( 3 - 10 )");
                int throwCount = 0;
                while (!(throwCount >= 3 && throwCount <= 10))
                {
                    throwCount = Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine("Liczba uzyskanych punktów: " + diceRoll(throwCount));
                Console.WriteLine("Jeszcze raz? (t/n) ");
                if (Console.ReadLine() != "t") break;
            }
        }
    }
}
