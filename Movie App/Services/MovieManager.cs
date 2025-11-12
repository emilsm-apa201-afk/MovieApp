using Movie_App.Models;
using Newtonsoft.Json;

namespace Movie_App.Services
{
    sealed class MovieManager
    {
        public static string path = "C:\\Users\\Silent Telecomp\\source\\repos\\Movie App\\Movie App\\Data\\movies.json";
        public static void Add(List<Movie> movies)
        {
            try
            {
                var json = JsonConvert.SerializeObject(movies, Formatting.Indented);
                using (StreamWriter sw = new StreamWriter(path))
                {
                    sw.WriteLine(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static List<Movie> Show()
        {
            try
            {
                string result;
                using (StreamReader sr = new StreamReader(path))
                {
                    result = sr.ReadToEnd();
                }

                List<Movie> movies = JsonConvert.DeserializeObject<List<Movie>>(result);
                return movies;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }


        public static void ShowAllMovies(string path)
        {

            List<Movie> movies;

            var json = File.ReadAllText(path);
            movies = JsonConvert.DeserializeObject<List<Movie>>(json) ?? new List<Movie>();


            if (movies.Count == 0)
            {
                Console.WriteLine("Film yoxdur!!!");
                return;
            }


            foreach (var movie in movies)
            {
                Console.WriteLine("=================================");
                
                Console.WriteLine($"Title: {movie.Title}");
                Console.WriteLine($"Year: {movie.Year}");
                Console.WriteLine($"Watched: {movie.Watched}");
                Console.WriteLine($"Genre: {movie.Genre}");
            }
        }
    }
}








