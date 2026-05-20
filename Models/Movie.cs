using System.ComponentModel.DataAnnotations;

namespace MovieArchive.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Film adı zorunludur.")]
    [StringLength(150, MinimumLength = 1, ErrorMessage = "Film adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Film Adı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür zorunludur.")]
    [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir.")]
    [Display(Name = "Tür")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yönetmen bilgisi zorunludur.")]
    [StringLength(100, ErrorMessage = "Yönetmen adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Yönetmen")]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yayın yılı zorunludur.")]
    [Range(1888, 2100, ErrorMessage = "Yıl 1888 ile 2100 arasında olmalıdır.")]
    [Display(Name = "Yayın Yılı")]
    public int ReleaseYear { get; set; }

    [Required(ErrorMessage = "Puan zorunludur.")]
    [Range(0.0, 10.0, ErrorMessage = "Puan 0 ile 10 arasında olmalıdır.")]
    [Display(Name = "Puan")]
    public double Rating { get; set; }

    [Display(Name = "Afiş Resmi")]
    [StringLength(300)]
    public string? PosterPath { get; set; }

    [Display(Name = "Favori")]
    public bool IsFavorite { get; set; }
}
