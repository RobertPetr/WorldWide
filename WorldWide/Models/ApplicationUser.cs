using Microsoft.AspNetCore.Identity;

namespace WorldWide.Models;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }

    public string? Bio { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}