
using System.ComponentModel.DataAnnotations;

namespace Fintcs.API.Entities;

public class PendingEdit
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Entity { get; set; } = string.Empty; // Society, Member, etc.
    
    public int EntityId { get; set; }
    
    public string PayloadJson { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    
    public int CreatedByUserId { get; set; }
    
    public bool ApprovedByAllUsers { get; set; }
    
    public DateTime CreatedAt { get; set; }
}
