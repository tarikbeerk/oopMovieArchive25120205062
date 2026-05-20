using MovieArchive.Models;

namespace MovieArchive.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        if (db.Movies.Any()) return;

        db.Movies.AddRange(
            new Movie { Title = "Inception", Genre = "Bilim Kurgu", Director = "Christopher Nolan", ReleaseYear = 2010, Rating = 8.8, IsFavorite = true },
            new Movie { Title = "The Shawshank Redemption", Genre = "Drama", Director = "Frank Darabont", ReleaseYear = 1994, Rating = 9.3, IsFavorite = true },
            new Movie { Title = "Interstellar", Genre = "Bilim Kurgu", Director = "Christopher Nolan", ReleaseYear = 2014, Rating = 8.6 },
            new Movie { Title = "Üç Maymun", Genre = "Drama", Director = "Nuri Bilge Ceylan", ReleaseYear = 2008, Rating = 7.5 },
            new Movie { Title = "The Dark Knight", Genre = "Aksiyon", Director = "Christopher Nolan", ReleaseYear = 2008, Rating = 9.0 }
        );

        db.SaveChanges();
    }
}
