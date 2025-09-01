
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Month
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(10)]
    public string Code { get; set; } = string.Empty; // JAN, FEB, etc.
}
