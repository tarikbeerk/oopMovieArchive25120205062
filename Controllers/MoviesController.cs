using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieArchive.Data;
using MovieArchive.Models;

namespace MovieArchive.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long MaxImageSizeBytes = 5 * 1024 * 1024; 

    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index(string? searchString, string? genre, bool favoritesOnly = false)
    {
        var genres = await _context.Movies
            .Select(m => m.Genre)
            .Distinct()
            .OrderBy(g => g)
            .ToListAsync();

        ViewBag.Genres = genres;
        ViewBag.CurrentSearch = searchString;
        ViewBag.CurrentGenre = genre;
        ViewBag.FavoritesOnly = favoritesOnly;
        ViewBag.FavoriteCount = await _context.Movies.CountAsync(m => m.IsFavorite);

        var query = _context.Movies.AsQueryable();

        if (favoritesOnly)
        {
            query = query.Where(m => m.IsFavorite);
        }

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var s = searchString.Trim();
            query = query.Where(m => m.Title.Contains(s) || m.Director.Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(m => m.Genre == genre);
        }

        var list = await query.OrderByDescending(m => m.Id).ToListAsync();
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorite(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        movie.IsFavorite = !movie.IsFavorite;
        await _context.SaveChangesAsync();

        return Json(new
        {
            id = movie.Id,
            isFavorite = movie.IsFavorite,
            favoriteCount = await _context.Movies.CountAsync(m => m.IsFavorite)
        });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        return View(movie);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Genre,Director,ReleaseYear,Rating")] Movie movie,
        IFormFile? posterFile)
    {
        if (posterFile != null && posterFile.Length > 0 && !IsValidImage(posterFile, out var imageError))
        {
            ModelState.AddModelError(nameof(posterFile), imageError);
        }

        if (ModelState.IsValid)
        {
            if (posterFile != null && posterFile.Length > 0)
            {
                movie.PosterPath = await SavePosterAsync(posterFile);
            }

            _context.Add(movie);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"\"{movie.Title}\" başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        return View(movie);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Title,Genre,Director,ReleaseYear,Rating,PosterPath,IsFavorite")] Movie movie,
        IFormFile? posterFile,
        bool removePoster = false)
    {
        if (id != movie.Id) return NotFound();

        if (posterFile != null && posterFile.Length > 0 && !IsValidImage(posterFile, out var imageError))
        {
            ModelState.AddModelError(nameof(posterFile), imageError);
        }

        if (ModelState.IsValid)
        {
            try
            {
                if (removePoster && !string.IsNullOrEmpty(movie.PosterPath))
                {
                    DeletePosterFile(movie.PosterPath);
                    movie.PosterPath = null;
                }

                if (posterFile != null && posterFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(movie.PosterPath))
                    {
                        DeletePosterFile(movie.PosterPath);
                    }
                    movie.PosterPath = await SavePosterAsync(posterFile);
                }

                _context.Update(movie);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"\"{movie.Title}\" başarıyla güncellendi.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Movies.AnyAsync(e => e.Id == movie.Id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(movie);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            if (!string.IsNullOrEmpty(movie.PosterPath))
            {
                DeletePosterFile(movie.PosterPath);
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"\"{movie.Title}\" silindi.";
        }

        return RedirectToAction(nameof(Index));
    }


    private bool IsValidImage(IFormFile file, out string error)
    {
        error = string.Empty;

        if (file.Length > MaxImageSizeBytes)
        {
            error = "Afiş resmi en fazla 5 MB olabilir.";
            return false;
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(ext))
        {
            error = "Sadece .jpg, .jpeg, .png, .webp, .gif uzantıları desteklenir.";
            return false;
        }

        return true;
    }

    private async Task<string> SavePosterAsync(IFormFile file)
    {
        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsFolder = Path.Combine(webRoot, "uploads", "posters");

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/posters/{fileName}";
    }

    private void DeletePosterFile(string posterPath)
    {
        try
        {
            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var relative = posterPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(webRoot, relative);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
        catch
        {
        }
    }
}
