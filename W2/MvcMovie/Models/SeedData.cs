using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "Interstellar",
                    ReleaseDate = DateTime.Parse("2014-11-07"),
                    Genre = "Sci-Fi",
                    Price = 12.99M,
                    Rating = "PG-13"
                },
                new Movie
                {
                    Title = "Howl's Moving Castle",
                    ReleaseDate = DateTime.Parse("2004-11-20"),
                    Genre = "Fantasy",
                    Price = 9.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Pride and Prejudice",
                    ReleaseDate = DateTime.Parse("2005-11-11"),
                    Genre = "Romance",
                    Price = 10.99M,
                    Rating = "PG"
                }
            );
            context.SaveChanges();
        }
    }
}