
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.DTOs;

public class MonthlyDemandDto
{
    public int Id { get; set; }
    public int SocietyId { get; set; }
    public string? SocietyName { get; set; }
    public int MonthId { get; set; }
    public string? MonthName { get; set; }
    public int YearId { get; set; }
    public int YearValue { get; set; }
    public decimal TotalDemand { get; set; }
    public decimal TotalCollection { get; set; }
    public decimal TotalOutstanding { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<MonthlyDemandRowDto> Rows { get; set; } = new List<MonthlyDemandRowDto>();
}

public class MonthlyDemandRowDto
{
    public int Id { get; set; }
    public string MemberNo { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public decimal ShareAmount { get; set; }
    public decimal LoanAmount { get; set; }
    public decimal OtherAmount { get; set; }
    public decimal TotalDemand { get; set; }
    public decimal Collection { get; set; }
    public decimal Outstanding { get; set; }
}

public class CreateMonthlyDemandDto
{
    [Required]
    public int SocietyId { get; set; }
    [Required]
    public int MonthId { get; set; }
    [Required]
    public int YearId { get; set; }
    public List<CreateMonthlyDemandRowDto> Rows { get; set; } = new List<CreateMonthlyDemandRowDto>();
}

public class CreateMonthlyDemandRowDto
{
    [Required]
    public string MemberNo { get; set; } = string.Empty;
    [Required]
    public string MemberName { get; set; } = string.Empty;
    public decimal ShareAmount { get; set; }
    public decimal LoanAmount { get; set; }
    public decimal OtherAmount { get; set; }
    public decimal Collection { get; set; }
}

public class UpdateMonthlyDemandDto
{
    public List<UpdateMonthlyDemandRowDto> Rows { get; set; } = new List<UpdateMonthlyDemandRowDto>();
}

public class UpdateMonthlyDemandRowDto
{
    public int? Id { get; set; }
    public decimal ShareAmount { get; set; }
    public decimal LoanAmount { get; set; }
    public decimal OtherAmount { get; set; }
    public decimal Collection { get; set; }
}
