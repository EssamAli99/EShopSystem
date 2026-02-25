namespace EShop.Application.DTOs;

public record LoginDto(string Email, string Password);
public record AuthResponseDto(bool IsSuccess, string Message, string? Token = null);
public class RegisterDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}