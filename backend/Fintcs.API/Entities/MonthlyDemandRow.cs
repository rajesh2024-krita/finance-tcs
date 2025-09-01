
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class MonthlyDemandRow
{
    public int Id { get; set; }
    
    public int HeaderId { get; set; }
    
    [StringLength(20)]
    public string EDPNo { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string MemberName { get; set; } = string.Empty;
    
    public decimal LoanAmt { get; set; }
    
    public decimal CD { get; set; }
    
    public decimal Loan { get; set; }
    
    public decimal Interest { get; set; }
    
    public decimal ELoan { get; set; }
    
    public decimal InterestExtra { get; set; }
    
    public decimal Net { get; set; }
    
    public decimal IntDue { get; set; }
    
    public decimal PInt { get; set; }
    
    public decimal PDed { get; set; }
    
    public decimal LAS { get; set; }
    
    public decimal Int { get; set; }
    
    public decimal LASIntDue { get; set; }
    
    // Navigation properties
    public MonthlyDemandHeader Header { get; set; } = null!;
}
