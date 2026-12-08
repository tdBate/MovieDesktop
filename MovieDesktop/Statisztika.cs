using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDesktop
{
    internal class Statisztika
    {
        private static List<Movie> movies = new List<Movie>();

        public static void Run() {
            try
            {
                movies = Database.GetMovies();
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Nem sikerült kapcsolódni az adatbázishoz");
                Console.WriteLine(ex.Message);

                Environment.Exit(1);
            }

            //függvények meghívása
            Console.WriteLine(movies.Count());

            AtlagosErtekeles();
            LegmagasabbErtekeles();
        }

        private static void AtlagosErtekeles()
        {
            double atlag = movies.Average(m=> m.Rating);

            Console.WriteLine($"A filmek átlagos értékelése: {atlag:F2}");
        }

        private static void LegmagasabbErtekeles()
        {
            Movie film = movies.OrderByDescending(m => m.Rating).FirstOrDefault();

            Console.WriteLine($"Legmagasabb értékelés: {film.Title}");
        }

        private static void FilmekSzama2000Utan()
        {
            int db = movies.Count(m => m.Year > 2000);

            Console.WriteLine(db);
        }

        private static void KeresettMufajAlapjan()
        {
            Console.WriteLine("Add meg a keresett műfajt:");
            string mufaj = Console.ReadLine().Trim();

            var talalatok = movies.Where(m => m.Genre == mufaj).OrderByDescending(m=> m.Year);


        }
    }
}
