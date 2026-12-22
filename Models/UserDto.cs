using System.ComponentModel.DataAnnotations;

namespace UsersApi.Models;

// The data the client is allowed to send
public class UserDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "";

    [Phone, StringLength(20)]
    public string? Phone { get; set; }
}
