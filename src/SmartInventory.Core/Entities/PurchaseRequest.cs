using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartInventory.Core.Entities;

public class PurchaseRequest
{
    public long Id { get; set; }
    
    public long RequestedBy { get; set; }
    public User RequestedByUser { get; set; } = null!;
    
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    
    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Draft"; // Draft, PendingApproval, Approved, Rejected
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<PurchaseRequestItem> Items { get; set; } = new List<PurchaseRequestItem>();
}
