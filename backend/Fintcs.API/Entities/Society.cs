
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Society
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string City { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string Fax { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string Website { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string RegNo { get; set; } = string.Empty;
    
    // Interest rates
    public decimal InterestDividend { get; set; }
    public decimal InterestOD { get; set; }
    public decimal InterestCD { get; set; }
    public decimal InterestLoan { get; set; }
    public decimal InterestEmergencyLoan { get; set; }
    public decimal InterestLAS { get; set; }
    
    // Limits
    public decimal LimitShare { get; set; }
    public decimal LimitLoan { get; set; }
    public decimal LimitEmergencyLoan { get; set; }
    
    // Ch Bounce Charge
    public decimal ChBounceChargeAmount { get; set; }
    
    [StringLength(50)]
    public string ChBounceChargeMode { get; set; } = string.Empty; // Excess Provision, Cash, HDFC Bank, Inverter
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
    public ICollection<Member> Members { get; set; } = new List<Member>();
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
