
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Member
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(20)]
    public string MemNo { get; set; } = string.Empty; // MEM_001, MEM_002...
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string FatherHusbandName { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string OfficeAddress { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string City { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string PhoneOffice { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string Branch { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string PhoneRes { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string Mobile { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string Designation { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string ResidenceAddress { get; set; } = string.Empty;
    
    public DateTime? DOB { get; set; }
    
    public DateTime? DOJSociety { get; set; }
    
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    
    public DateTime? DOJOrg { get; set; }
    
    public DateTime? DOR { get; set; }
    
    [StringLength(200)]
    public string Nominee { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string NomineeRelation { get; set; } = string.Empty;
    
    public decimal OpeningBalanceValue { get; set; }
    
    [StringLength(10)]
    public string OpeningBalanceType { get; set; } = string.Empty; // Cr, Dr, CD
    
    // Bank details
    [StringLength(200)]
    public string BankName { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string PayableAt { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string AccountNo { get; set; } = string.Empty;
    
    // Status
    [StringLength(20)]
    public string Status { get; set; } = "Active"; // Active, Deactive
    
    public DateTime? StatusDate { get; set; }
    
    // Deductions (stored as JSON string)
    public string Deductions { get; set; } = string.Empty; // Share, Withdrawal, G Loan Instalment, E Loan Instalment
    
    // File uploads
    [StringLength(500)]
    public string PhotoPath { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string SignaturePath { get; set; } = string.Empty;
    
    public int SocietyId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Society Society { get; set; } = null!;
}
