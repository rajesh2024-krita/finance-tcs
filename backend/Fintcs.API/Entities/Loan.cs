
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Loan
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(20)]
    public string LoanNo { get; set; } = string.Empty; // LOAN_000001
    
    public int LoanTypeId { get; set; }
    
    public DateTime LoanDate { get; set; }
    
    [StringLength(20)]
    public string EDPNo { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public decimal LoanAmount { get; set; }
    
    public decimal PrevLoan { get; set; }
    
    public decimal NetLoan { get; set; }
    
    public int Installments { get; set; }
    
    public decimal InstallmentAmount { get; set; }
    
    public string Purpose { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string AuthorizedBy { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string PaymentMode { get; set; } = string.Empty; // Cash, Cheque, Opening
    
    public int? BankId { get; set; }
    
    [StringLength(50)]
    public string ChequeNo { get; set; } = string.Empty;
    
    public DateTime? ChequeDate { get; set; }
    
    public decimal Share { get; set; }
    
    public decimal CD { get; set; }
    
    public decimal LastSalary { get; set; }
    
    public decimal MWF { get; set; }
    
    public decimal PayAmount { get; set; }
    
    public string GivenJson { get; set; } = string.Empty; // JSON array of {MemNo, Name}
    
    public string TakenJson { get; set; } = string.Empty; // JSON array of {MemNo, Name}
    
    public int SocietyId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public LoanType LoanType { get; set; } = null!;
    public Bank? Bank { get; set; }
    public Society Society { get; set; } = null!;
}
