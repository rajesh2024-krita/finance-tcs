
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class LoanType
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
