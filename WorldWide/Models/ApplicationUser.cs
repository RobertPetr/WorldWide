using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WorldWide.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    [Display(Name = "Nume afișat")]
    public string? DisplayName { get; set; }

    [StringLength(500)]
    [Display(Name = "Biografie")]
    public string? Bio { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}