using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using WorldWide.Models;

namespace WorldWide.Models;

public class Trip
{
    public int TripId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? ShareToken { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public IdentityUser? Owner { get; set; }
}