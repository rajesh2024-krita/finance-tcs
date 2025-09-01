
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class MonthlyDemandHeader
{
    public int Id { get; set; }
    
    public int MonthId { get; set; }
    
    public int YearValue { get; set; }
    
    public int SocietyId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Month Month { get; set; } = null!;
    public Society Society { get; set; } = null!;
    public ICollection<MonthlyDemandRow> Rows { get; set; } = new List<MonthlyDemandRow>();
}
