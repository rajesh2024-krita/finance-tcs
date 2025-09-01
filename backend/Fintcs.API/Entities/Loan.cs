
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Loan
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(20)]
    public string LoanNo { get; set; } = string.Empty; // Auto-generated LOAN_000001, etc.
    
    public int MemberId { get; set; }
    
    public int LoanTypeId { get; set; }
    
    public int SocietyId { get; set; }
    
    public decimal Amount { get; set; }
    
    public decimal InterestRate { get; set; }
    
    public int TenureMonths { get; set; }
    
    public decimal EMI { get; set; }
    
    public DateTime StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    
    [StringLength(50)]
    public string Status { get; set; } = string.Empty; // Active, Closed, Defaulted
    
    public decimal OutstandingAmount { get; set; }
    
    [StringLength(500)]
    public string Purpose { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string Remarks { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Member Member { get; set; } = null!;
    public LoanType LoanType { get; set; } = null!;
    public Society Society { get; set; } = null!;
}
