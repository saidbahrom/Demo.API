using System.ComponentModel.DataAnnotations;

namespace Demo.API.Models;

public class RegisterDto
{
    [Required]
    public string Username { get; set; }

    [Required]
    [MinLength(6)]
    public string Password { get; set; }
    
    public string Role { get; set; } = "User";
}