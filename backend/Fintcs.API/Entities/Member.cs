using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Member
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string MemNo { get; set; } = string.Empty; // Auto-generated MEM_001, MEM_002, etc.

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

    public DateTime? DOB { get; set; }

    public DateTime? DOJ { get; set; } // Date of Joining

    [StringLength(20)]
    public string PFNo { get; set; } = string.Empty;

    [StringLength(20)]
    public string PPNo { get; set; } = string.Empty; // Passport No

    [StringLength(20)]
    public string ESINo { get; set; } = string.Empty;

    [StringLength(20)]
    public string PANNo { get; set; } = string.Empty;

    [StringLength(200)]
    public string Nominee { get; set; } = string.Empty;

    [StringLength(100)]
    public string NomineeRelation { get; set; } = string.Empty;

    public decimal OpeningBalanceValue { get; set; }

    [StringLength(10)]
    public string OpeningBalanceType { get; set; } = string.Empty; // Cr, Dr, CD

    [StringLength(200)]
    public string PhotoPath { get; set; } = string.Empty;

    [StringLength(200)]
    public string SignaturePath { get; set; } = string.Empty;

    // Deductions - comma separated values
    [StringLength(500)]
    public string Deductions { get; set; } = string.Empty;

    public int SocietyId { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Society Society { get; set; } = null!;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}