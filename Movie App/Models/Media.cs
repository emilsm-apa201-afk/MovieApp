using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_App.Models;

public abstract class Media
{
    public string Title { get; set; }
    public int Year { get; set; }

    public Media(string title, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new Exception("Title bos ola bilmez.");

        if (year < 0)
            throw new Exception("İl menfi ola bilmez.");

        Title = title;
        Year = year;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Title: {Title}, Year: {Year}");
    }
}