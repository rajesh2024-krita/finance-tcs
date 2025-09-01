
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class Voucher
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(20)]
    public string VoucherNo { get; set; } = string.Empty; // VCH_000001
    
    public int VoucherTypeId { get; set; }
    
    public DateTime Date { get; set; }
    
    [StringLength(50)]
    public string ChNo { get; set; } = string.Empty;
    
    public DateTime? ChequeDate { get; set; }
    
    public string Narration { get; set; } = string.Empty;
    
    public string Remarks { get; set; } = string.Empty;
    
    public DateTime? PassDate { get; set; }
    
    public int SocietyId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public VoucherType VoucherType { get; set; } = null!;
    public Society Society { get; set; } = null!;
    public ICollection<VoucherLine> Lines { get; set; } = new List<VoucherLine>();
}
