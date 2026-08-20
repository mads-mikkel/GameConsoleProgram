using System.ComponentModel.DataAnnotations.Schema;

using static System.Console;

namespace GameConsoleProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool done = false;

            while (!done)
            {
                ForegroundColor = ConsoleColor.White;
                Clear();

                WriteLine("Vælg menupunkt:");
                WriteLine("1. Vis alle spil\n2. Gem nyt spil\n3. Afslut");
                Write("Dit valg: ");

                string menuChoiceInput = ReadLine()!;
                switch (menuChoiceInput)
                {
                    case "1":
                        DisplayAll();
                        ReadKey();
                        break;
                    case "2":
                        WriteLine("you choose 1");
                        ReadKey();
                        break;
                    case "3":
                        done = true;
                        break;
                    default:
                        ForegroundColor = ConsoleColor.Red;
                        WriteLine("Input skal være et tal der er angivet i menuen. Prøv igen");
                        ForegroundColor = ConsoleColor.White;
                        ReadKey();
                        break;
                }
            }

            WriteLine("Farvel og tak!");
            Environment.Exit(0);
        }

        public static void DisplayAll()
        {
            // input
            string path = @"C:\Data\games.txt";

            // logic
            List<Game> games = GetGamesFromFile(path);

            // output
            foreach (Game game in games)
            {
                WriteLine($"Titel: {game.Title}, Studio: {game.Studio}, Genre: {game.Genre}, Dato: {game.ReleaseDate.ToString("yyyy-MM-dd")}");
            }
        }

        public static List<Game> GetGamesFromFile(string path)
        {
            // input
            List<Game> games = new();

            // logic
            using TextReader reader = new StreamReader(path);   // Opsæt en reader der skal læse fra tekstfilen.

            string line = "";
            while((line = reader.ReadLine()!) != null)
            {
                string[] chunks = line.Split('|');
                string title = chunks[0].Trim();
                string studio = chunks[1].Trim();
                string genre = chunks[2].Trim();
                DateTime date = DateTime.Parse(chunks[3].Trim());

                Game game = new()
                {
                    Title = title,
                    Studio = studio,
                    Genre = genre,
                    ReleaseDate = date
                };

                games.Add(game);
            }

            // output:
            return games;
        }
    }

    public class Game
    {
        public string Title { get; set; }
        public string Studio { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
    }
}
