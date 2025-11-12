using Movie_App.Models;
using Movie_App.Services;

class Program
{
    static void Main(string[] args)
    {
        string path = "C:\\Users\\Silent Telecomp\\source\\repos\\Movie App\\Movie App\\Data\\movies.json";
        Movie movie1 = new Movie("Interstellar", 2014, Genre.SciFi,false);
        Movie movie2 = new Movie("Fight Club", 1999, Genre.Drama,true);
       
        List<Movie> movies = new List<Movie> {movie1,movie2};
        movies.ForEach(movie => movie.DisplayInfo());
        Movie movie3 = new Movie("Inception", 2010, Genre.Drama,true);

        movies.Add(movie3);



        MovieManager.Add(movies);
        MovieManager.ShowAllMovies(path);


        
    }
}
