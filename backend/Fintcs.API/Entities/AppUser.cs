
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class AppUser
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(20)]
    public string Role { get; set; } = string.Empty; // SuperAdmin, SocietyAdmin, User, Member
    
    [StringLength(20)]
    public string EDPNo { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string AddressO { get; set; } = string.Empty; // Office Address
    
    [StringLength(500)]
    public string AddressR { get; set; } = string.Empty; // Residential Address
    
    [StringLength(100)]
    public string Designation { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string PhoneO { get; set; } = string.Empty; // Office Phone
    
    [StringLength(20)]
    public string PhoneR { get; set; } = string.Empty; // Residential Phone
    
    [StringLength(20)]
    public string Mobile { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public int? SocietyId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Society? Society { get; set; }
}
