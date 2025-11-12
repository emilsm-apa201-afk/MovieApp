using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Movie_App.Interfaces;

namespace Movie_App.Models;

public class Movie : Media, IPlayable
{
    public Genre Genre { get; set; }
    public bool Watched { get; set; }

    public Movie(string title, int year, Genre genre, bool watched = false)
        : base(title, year)
    {
        Genre = genre;
        Watched = watched;
    }

    public void MarkAsWatched()
    {
        Watched = true;
    }

    public void MarkAsUnwatched()
    {
        Watched = false;
    }

    public void Play()
    {
        Console.WriteLine($"Playing {Title}...");
    }

    public void Stop()
    {
        Console.WriteLine($"{Title} stopped.");
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"{Title} ({Year}) - {Genre} - Watched: {Watched}");
    }
}

