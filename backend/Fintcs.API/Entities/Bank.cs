
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Bank
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
}
