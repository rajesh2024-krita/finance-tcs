
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.DTOs;

public class LoanDto
{
    public int Id { get; set; }
    public string LoanNo { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string? MemberName { get; set; }
    public string? MemberNo { get; set; }
    public int LoanTypeId { get; set; }
    public string? LoanTypeName { get; set; }
    public int SocietyId { get; set; }
    public string? SocietyName { get; set; }
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TenureMonths { get; set; }
    public decimal EMI { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal OutstandingAmount { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateLoanDto
{
    [Required]
    public int MemberId { get; set; }
    [Required]
    public int LoanTypeId { get; set; }
    [Required]
    public int SocietyId { get; set; }
    [Required]
    public decimal Amount { get; set; }
    [Required]
    public decimal InterestRate { get; set; }
    [Required]
    public int TenureMonths { get; set; }
    [Required]
    public decimal EMI { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Active";
    public string Purpose { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
}

public class UpdateLoanDto
{
    [Required]
    public decimal Amount { get; set; }
    [Required]
    public decimal InterestRate { get; set; }
    [Required]
    public int TenureMonths { get; set; }
    [Required]
    public decimal EMI { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal OutstandingAmount { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
}
