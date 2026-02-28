using System.ComponentModel.DataAnnotations;
using EShop.Shared.DTOs;

namespace EShop.MVC.Models;

public class RegisterViewModel : RegisterDto
{
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}