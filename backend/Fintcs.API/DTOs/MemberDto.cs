
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.DTOs;

public class MemberDto
{
    public int Id { get; set; }
    public string MemNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AddressO { get; set; } = string.Empty;
    public string AddressR { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string PhoneO { get; set; } = string.Empty;
    public string PhoneR { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime? DOB { get; set; }
    public DateTime? DOJ { get; set; }
    public string PFNo { get; set; } = string.Empty;
    public string PPNo { get; set; } = string.Empty;
    public string ESINo { get; set; } = string.Empty;
    public string PANNo { get; set; } = string.Empty;
    public string Nominee { get; set; } = string.Empty;
    public string NomineeRelation { get; set; } = string.Empty;
    public decimal OpeningBalanceValue { get; set; }
    public string OpeningBalanceType { get; set; } = string.Empty;
    public string PhotoPath { get; set; } = string.Empty;
    public string SignaturePath { get; set; } = string.Empty;
    public string Deductions { get; set; } = string.Empty;
    public int SocietyId { get; set; }
    public string? SocietyName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateMemberDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string AddressO { get; set; } = string.Empty;
    public string AddressR { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string PhoneO { get; set; } = string.Empty;
    public string PhoneR { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime? DOB { get; set; }
    public DateTime? DOJ { get; set; }
    public string PFNo { get; set; } = string.Empty;
    public string PPNo { get; set; } = string.Empty;
    public string ESINo { get; set; } = string.Empty;
    public string PANNo { get; set; } = string.Empty;
    public string Nominee { get; set; } = string.Empty;
    public string NomineeRelation { get; set; } = string.Empty;
    public decimal OpeningBalanceValue { get; set; }
    public string OpeningBalanceType { get; set; } = string.Empty;
    public string PhotoPath { get; set; } = string.Empty;
    public string SignaturePath { get; set; } = string.Empty;
    public string Deductions { get; set; } = string.Empty;
    [Required]
    public int SocietyId { get; set; }
}

public class UpdateMemberDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string AddressO { get; set; } = string.Empty;
    public string AddressR { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string PhoneO { get; set; } = string.Empty;
    public string PhoneR { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime? DOB { get; set; }
    public DateTime? DOJ { get; set; }
    public string PFNo { get; set; } = string.Empty;
    public string PPNo { get; set; } = string.Empty;
    public string ESINo { get; set; } = string.Empty;
    public string PANNo { get; set; } = string.Empty;
    public string Nominee { get; set; } = string.Empty;
    public string NomineeRelation { get; set; } = string.Empty;
    public decimal OpeningBalanceValue { get; set; }
    public string OpeningBalanceType { get; set; } = string.Empty;
    public string PhotoPath { get; set; } = string.Empty;
    public string SignaturePath { get; set; } = string.Empty;
    public string Deductions { get; set; } = string.Empty;
}
