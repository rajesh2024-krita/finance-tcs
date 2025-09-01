
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.DTOs;

public class SocietyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string RegNo { get; set; } = string.Empty;
    public decimal InterestDividend { get; set; }
    public decimal InterestOD { get; set; }
    public decimal InterestCD { get; set; }
    public decimal InterestLoan { get; set; }
    public decimal InterestEmergencyLoan { get; set; }
    public decimal InterestLAS { get; set; }
    public decimal LimitShare { get; set; }
    public decimal LimitLoan { get; set; }
    public decimal LimitEmergencyLoan { get; set; }
    public decimal ChBounceChargeAmount { get; set; }
    public string ChBounceChargeMode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class SocietyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string RegNo { get; set; } = string.Empty;
    public decimal InterestDividend { get; set; }
    public decimal InterestOD { get; set; }
    public decimal InterestCD { get; set; }
    public decimal InterestLoan { get; set; }
    public decimal InterestEmergencyLoan { get; set; }
    public decimal InterestLAS { get; set; }
    public decimal LimitShare { get; set; }
    public decimal LimitLoan { get; set; }
    public decimal LimitEmergencyLoan { get; set; }
    public decimal ChBounceChargeAmount { get; set; }
    public string ChBounceChargeMode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateSocietyDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string RegNo { get; set; } = string.Empty;
    public decimal InterestDividend { get; set; }
    public decimal InterestOD { get; set; }
    public decimal InterestCD { get; set; }
    public decimal InterestLoan { get; set; }
    public decimal InterestEmergencyLoan { get; set; }
    public decimal InterestLAS { get; set; }
    public decimal LimitShare { get; set; }
    public decimal LimitLoan { get; set; }
    public decimal LimitEmergencyLoan { get; set; }
    public decimal ChBounceChargeAmount { get; set; }
    public string ChBounceChargeMode { get; set; } = string.Empty;
}

public class UpdateSocietyDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string RegNo { get; set; } = string.Empty;
    public decimal InterestDividend { get; set; }
    public decimal InterestOD { get; set; }
    public decimal InterestCD { get; set; }
    public decimal InterestLoan { get; set; }
    public decimal InterestEmergencyLoan { get; set; }
    public decimal InterestLAS { get; set; }
    public decimal LimitShare { get; set; }
    public decimal LimitLoan { get; set; }
    public decimal LimitEmergencyLoan { get; set; }
    public decimal ChBounceChargeAmount { get; set; }
    public string ChBounceChargeMode { get; set; } = string.Empty;
}
