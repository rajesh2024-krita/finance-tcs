
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.DTOs;

public class VoucherDto
{
    public int Id { get; set; }
    public string VoucherNo { get; set; } = string.Empty;
    public int SocietyId { get; set; }
    public string? SocietyName { get; set; }
    public int VoucherTypeId { get; set; }
    public string? VoucherTypeName { get; set; }
    public int MonthId { get; set; }
    public string? MonthName { get; set; }
    public int YearId { get; set; }
    public int YearValue { get; set; }
    public DateTime VoucherDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<VoucherLineDto> VoucherLines { get; set; } = new List<VoucherLineDto>();
}

public class VoucherLineDto
{
    public int Id { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
}

public class CreateVoucherDto
{
    [Required]
    public int SocietyId { get; set; }
    [Required]
    public int VoucherTypeId { get; set; }
    [Required]
    public int MonthId { get; set; }
    [Required]
    public int YearId { get; set; }
    [Required]
    public DateTime VoucherDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<CreateVoucherLineDto> VoucherLines { get; set; } = new List<CreateVoucherLineDto>();
}

public class CreateVoucherLineDto
{
    [Required]
    public string AccountName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
}

public class UpdateVoucherDto
{
    [Required]
    public int VoucherTypeId { get; set; }
    [Required]
    public int MonthId { get; set; }
    [Required]
    public int YearId { get; set; }
    [Required]
    public DateTime VoucherDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<UpdateVoucherLineDto> VoucherLines { get; set; } = new List<UpdateVoucherLineDto>();
}

public class UpdateVoucherLineDto
{
    public int? Id { get; set; }
    [Required]
    public string AccountName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
}
