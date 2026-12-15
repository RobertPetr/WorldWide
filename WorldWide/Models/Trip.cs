using System.ComponentModel.DataAnnotations;

namespace WorldWide.Models;

public class Trip
{
    public int TripId { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 3,
    ErrorMessage = "Titlul trebuie să aibă între 3 și 50 de caractere.")]
    [Display(Name = "Titlu")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Descriere")]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Data începerii")]
    public DateTime StartDate { get; set; }

    [Required]
    [Display(Name = "Data încheierii")]
    public DateTime EndDate { get; set; }

    public string? ShareToken { get; set; }

    public string? OwnerId { get; set; }

    public virtual ApplicationUser? Owner { get; set; }

    public virtual ICollection<ItineraryDay> ItineraryDays { get; set; } = new List<ItineraryDay>();
}