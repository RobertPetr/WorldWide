using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WorldWide.Models;

public class Review
{
    public int Id { get; set; }
    
    [Required]
    public double Rating { get; set; }
    
    [Required]
    public DateTime DateCreated { get; set; }
    
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public int UserId { get; set; }
    
    [ValidateNever]
    public ApplicationUser User { get; set; }
}