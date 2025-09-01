
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Role { get; set; } = string.Empty;
    public string EDPNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AddressO { get; set; } = string.Empty;
    public string AddressR { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string PhoneO { get; set; } = string.Empty;
    public string PhoneR { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int? SocietyId { get; set; }
    public string? SocietyName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateUserDto
{
    [Required]
    public string Role { get; set; } = string.Empty;
    public string EDPNo { get; set; } = string.Empty;
    [Required]
    public string Name { get; set; } = string.Empty;
    public string AddressO { get; set; } = string.Empty;
    public string AddressR { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string PhoneO { get; set; } = string.Empty;
    public string PhoneR { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    public int? SocietyId { get; set; }
}

public class UpdateUserDto
{
    [Required]
    public string Role { get; set; } = string.Empty;
    public string EDPNo { get; set; } = string.Empty;
    [Required]
    public string Name { get; set; } = string.Empty;
    public string AddressO { get; set; } = string.Empty;
    public string AddressR { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string PhoneO { get; set; } = string.Empty;
    public string PhoneR { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
    public int? SocietyId { get; set; }
}
