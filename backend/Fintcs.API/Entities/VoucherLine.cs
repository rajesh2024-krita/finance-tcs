
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class VoucherLine
{
    public int Id { get; set; }
    
    public int VoucherId { get; set; }
    
    [StringLength(200)]
    public string Particulars { get; set; } = string.Empty;
    
    public decimal Debit { get; set; }
    
    public decimal Credit { get; set; }
    
    [StringLength(10)]
    public string DbCr { get; set; } = string.Empty; // Debit, Credit
    
    public decimal Ibldbc { get; set; }
    
    // Navigation properties
    public Voucher Voucher { get; set; } = null!;
}
